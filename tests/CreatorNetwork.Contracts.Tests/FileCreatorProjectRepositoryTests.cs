using System.Diagnostics;
using CreatorNetwork.Authoring;
using CreatorNetwork.Contracts;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

public sealed class FileCreatorProjectRepositoryTests
{
    [Fact]
    public async Task CommitPersistsHistoryAndResolvesInterruptedRetryAcrossInstances()
    {
        using var directory = new TemporaryDirectory();
        var assets = new AvailableAssets("asset:source");
        var firstRepository = new FileCreatorProjectRepository(directory.Path, assets);
        var revision = Revision("project:one", 1, null, "asset:source");

        CreatorProjectCommitResult committed = await firstRepository.CommitAsync(
            new CreatorProjectCommitRequest("owner:one", "attempt:one", null, revision));
        var reopened = new FileCreatorProjectRepository(directory.Path, assets);

        CreatorProjectCommitResult? replay = await reopened.FindCommitAsync(
            "owner:one", "project:one", "attempt:one");
        CreatorProjectCommitResult duplicate = await reopened.CommitAsync(
            new CreatorProjectCommitRequest("owner:one", "attempt:one", null, revision));
        CreatorProjectReadResult history = await reopened.ReadAsync("owner:one", "project:one");

        Assert.Equal(CreatorProjectCommitStatus.Committed, committed.Status);
        Assert.Equal(CreatorProjectCommitStatus.Replayed, replay!.Status);
        Assert.Equal(CreatorProjectCommitStatus.Replayed, duplicate.Status);
        Assert.Single(history.Revisions);
        Assert.Equal(1L, history.HeadRevision);
    }

    [Fact]
    public async Task ExactRetryReplaysCommittedReceiptAfterAssetBecomesUnavailable()
    {
        using var directory = new TemporaryDirectory();
        var assets = new AvailableAssets("asset:source");
        var repository = new FileCreatorProjectRepository(directory.Path, assets);
        var request = new CreatorProjectCommitRequest(
            "owner:one", "attempt:one", null, Revision("project:one", 1, null, "asset:source"));

        CreatorProjectCommitResult committed = await repository.CommitAsync(request);
        assets.Remove("asset:source");
        CreatorProjectCommitResult replay = await repository.CommitAsync(request);
        CreatorProjectReadResult history = await repository.ReadAsync("owner:one", "project:one");

        Assert.Equal(CreatorProjectCommitStatus.Committed, committed.Status);
        Assert.Equal(CreatorProjectCommitStatus.Replayed, replay.Status);
        Assert.Equal(committed.Receipt, replay.Receipt);
        Assert.Equal(CreatorProjectReadStatus.Incomplete, history.Status);
        Assert.Single(history.Revisions);
        Assert.Equal(1L, history.HeadRevision);
    }

    [Fact]
    public async Task SeparateRepositoryInstancesSerializeConcurrentWritersAtTheSameHead()
    {
        using var directory = new TemporaryDirectory();
        var assets = new AvailableAssets("asset:source", "asset:final");
        var first = new FileCreatorProjectRepository(directory.Path, assets);
        var second = new FileCreatorProjectRepository(directory.Path, assets);
        await first.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:create", null, Revision("project:one", 1, null, "asset:source")));

        CreatorProjectCommitResult[] results = await Task.WhenAll(
            first.CommitAsync(new CreatorProjectCommitRequest(
                "owner:one", "attempt:left", 1, Revision("project:one", 2, 1, "asset:final"))),
            second.CommitAsync(new CreatorProjectCommitRequest(
                "owner:one", "attempt:right", 1, Revision("project:one", 2, 1, "asset:final"))));

        Assert.Single(results, result => result.Status == CreatorProjectCommitStatus.Committed);
        Assert.Single(results, result => result.Status == CreatorProjectCommitStatus.Conflict);
        CreatorProjectReadResult history = await first.ReadAsync("owner:one", "project:one");
        Assert.Equal(new long[] { 1, 2 }, history.Revisions.Select(revision => revision.Revision));
    }


    [Fact]
    public async Task IndependentProcessesSerializeConcurrentWritersAtTheSameHead()
    {
        using var directory = new TemporaryDirectory();
        var assets = new AvailableAssets("asset:source", "asset:final");
        var repository = new FileCreatorProjectRepository(directory.Path, assets);
        await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:create", null, Revision("project:one", 1, null, "asset:source")));

        string leftResult = System.IO.Path.Combine(directory.Path, "left.result");
        string rightResult = System.IO.Path.Combine(directory.Path, "right.result");
        using Process left = StartChildProcessCommit(directory.Path, "attempt:left", leftResult);
        using Process right = StartChildProcessCommit(directory.Path, "attempt:right", rightResult);

        Task<string> leftOutput = left.StandardOutput.ReadToEndAsync();
        Task<string> leftError = left.StandardError.ReadToEndAsync();
        Task<string> rightOutput = right.StandardOutput.ReadToEndAsync();
        Task<string> rightError = right.StandardError.ReadToEndAsync();
        await Task.WhenAll(left.WaitForExitAsync(), right.WaitForExitAsync());
        string[] diagnostics = await Task.WhenAll(leftOutput, leftError, rightOutput, rightError);

        Assert.True(left.ExitCode == 0,
            $"Left child process failed with exit code {left.ExitCode}. stdout: {diagnostics[0]} stderr: {diagnostics[1]}");
        Assert.True(right.ExitCode == 0,
            $"Right child process failed with exit code {right.ExitCode}. stdout: {diagnostics[2]} stderr: {diagnostics[3]}");
        string[] outcomes = await Task.WhenAll(
            File.ReadAllTextAsync(leftResult), File.ReadAllTextAsync(rightResult));
        Assert.Single(outcomes, outcome => outcome == CreatorProjectCommitStatus.Committed.ToString());
        Assert.Single(outcomes, outcome => outcome == CreatorProjectCommitStatus.Conflict.ToString());

        string readerResult = System.IO.Path.Combine(directory.Path, "reader.result");
        using Process reader = StartChildProcessRead(directory.Path, readerResult);
        Task<string> readerOutput = reader.StandardOutput.ReadToEndAsync();
        Task<string> readerError = reader.StandardError.ReadToEndAsync();
        await reader.WaitForExitAsync();
        string[] readerDiagnostics = await Task.WhenAll(readerOutput, readerError);
        Assert.True(reader.ExitCode == 0,
            $"Reader child process failed with exit code {reader.ExitCode}. stdout: {readerDiagnostics[0]} stderr: {readerDiagnostics[1]}");
        Assert.Equal("Found|2|1,2", await File.ReadAllTextAsync(readerResult));

        CreatorProjectReadResult history = await repository.ReadAsync("owner:one", "project:one");
        Assert.Equal(new long[] { 1, 2 }, history.Revisions.Select(revision => revision.Revision));
    }

    [Fact]
    public async Task CommitRemovesAbandonedTemporaryAggregateAfterInterruptedWrite()
    {
        using var directory = new TemporaryDirectory();
        var assets = new AvailableAssets("asset:source", "asset:final");
        var repository = new FileCreatorProjectRepository(directory.Path, assets);
        await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:create", null, Revision("project:one", 1, null, "asset:source")));

        string aggregatePath = Directory.GetFiles(directory.Path, "*.project.json").Single();
        string abandonedTemporary = aggregatePath + ".interrupted.tmp";
        await File.WriteAllTextAsync(abandonedTemporary, "incomplete aggregate bytes");

        CreatorProjectReadResult beforeRecovery = await repository.ReadAsync("owner:one", "project:one");
        Assert.Equal(CreatorProjectReadStatus.Found, beforeRecovery.Status);
        Assert.True(File.Exists(abandonedTemporary));

        CreatorProjectCommitResult appended = await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:append", 1, Revision("project:one", 2, 1, "asset:final")));

        Assert.Equal(CreatorProjectCommitStatus.Committed, appended.Status);
        Assert.False(File.Exists(abandonedTemporary));
        CreatorProjectReadResult history = await repository.ReadAsync("owner:one", "project:one");
        Assert.Equal(new long[] { 1, 2 }, history.Revisions.Select(revision => revision.Revision));
    }

    [Fact]
    public async Task NewWriterRecoversExclusiveLeaseAfterHolderProcessIsTerminated()
    {
        using var directory = new TemporaryDirectory();
        var assets = new AvailableAssets("asset:source", "asset:final");
        var repository = new FileCreatorProjectRepository(directory.Path, assets);
        await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:create", null, Revision("project:one", 1, null, "asset:source")));

        string aggregatePath = Directory.GetFiles(directory.Path, "*.project.json").Single();
        string readyPath = System.IO.Path.Combine(directory.Path, "holder.ready");
        using Process holder = StartChildProcessLock(aggregatePath + ".lock", readyPath);
        Task<string> output = holder.StandardOutput.ReadToEndAsync();
        Task<string> error = holder.StandardError.ReadToEndAsync();

        for (int attempt = 0; attempt < 200 && !File.Exists(readyPath); attempt++)
            await Task.Delay(TimeSpan.FromMilliseconds(25));

        if (!File.Exists(readyPath))
        {
            string[] diagnostics = await Task.WhenAll(output, error);
            throw new InvalidOperationException(
                $"Lock-holder process did not acquire its lease. stdout: {diagnostics[0]} stderr: {diagnostics[1]}");
        }

        holder.Kill(entireProcessTree: true);
        await holder.WaitForExitAsync();
        await Task.WhenAll(output, error);

        CreatorProjectCommitResult appended = await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:after-termination", 1, Revision("project:one", 2, 1, "asset:final")));
        Assert.Equal(CreatorProjectCommitStatus.Committed, appended.Status);
        CreatorProjectReadResult history = await repository.ReadAsync("owner:one", "project:one");
        Assert.Equal(new long[] { 1, 2 }, history.Revisions.Select(revision => revision.Revision));
    }

    [Fact]
    public async Task ChildProcessCommitWorker()
    {
        string? directory = Environment.GetEnvironmentVariable("CREATOR_PROJECT_PROCESS_DIR");
        if (string.IsNullOrWhiteSpace(directory))
            return;

        string attempt = Environment.GetEnvironmentVariable("CREATOR_PROJECT_PROCESS_ATTEMPT")
            ?? throw new InvalidOperationException("Child process attempt ID is missing.");
        string resultPath = Environment.GetEnvironmentVariable("CREATOR_PROJECT_PROCESS_RESULT")
            ?? throw new InvalidOperationException("Child process result path is missing.");
        var repository = new FileCreatorProjectRepository(
            directory, new AvailableAssets("asset:source", "asset:final"));
        CreatorProjectCommitResult result = await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", attempt, 1, Revision("project:one", 2, 1, "asset:final")));
        await File.WriteAllTextAsync(resultPath, result.Status.ToString());
    }

    [Fact]
    public async Task ChildProcessReadWorker()
    {
        string? directory = Environment.GetEnvironmentVariable("CREATOR_PROJECT_PROCESS_DIR");
        if (string.IsNullOrWhiteSpace(directory))
            return;

        string resultPath = Environment.GetEnvironmentVariable("CREATOR_PROJECT_PROCESS_READ_RESULT")
            ?? throw new InvalidOperationException("Reader child process result path is missing.");
        var repository = new FileCreatorProjectRepository(
            directory, new AvailableAssets("asset:source", "asset:final"));
        CreatorProjectReadResult history = await repository.ReadAsync("owner:one", "project:one");
        string revisions = string.Join(",", history.Revisions.Select(revision => revision.Revision));
        await File.WriteAllTextAsync(resultPath, $"{history.Status}|{history.HeadRevision}|{revisions}");
    }

    [Fact]
    public async Task ChildProcessLockHolderWorker()
    {
        string? lockPath = Environment.GetEnvironmentVariable("CREATOR_PROJECT_PROCESS_LOCK_PATH");
        if (string.IsNullOrWhiteSpace(lockPath))
            return;

        string readyPath = Environment.GetEnvironmentVariable("CREATOR_PROJECT_PROCESS_LOCK_READY")
            ?? throw new InvalidOperationException("Lock-holder ready path is missing.");
        await using var lease = new FileStream(
            lockPath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.Asynchronous);
        await File.WriteAllTextAsync(readyPath, "locked");
        await Task.Delay(Timeout.InfiniteTimeSpan);
    }

    private static Process StartChildProcessLock(string lockPath, string readyPath)
    {
        string project = FindTestProjectPath();
        string configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent?.Name
            ?? throw new InvalidOperationException("Unable to determine the active test build configuration.");
        var start = new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add("test");
        start.ArgumentList.Add(project);
        start.ArgumentList.Add("--configuration");
        start.ArgumentList.Add(configuration);
        start.ArgumentList.Add("--no-build");
        start.ArgumentList.Add("--no-restore");
        start.ArgumentList.Add("--filter");
        start.ArgumentList.Add("FullyQualifiedName~ChildProcessLockHolderWorker");
        start.Environment["CREATOR_PROJECT_PROCESS_LOCK_PATH"] = lockPath;
        start.Environment["CREATOR_PROJECT_PROCESS_LOCK_READY"] = readyPath;
        return Process.Start(start)
            ?? throw new InvalidOperationException("Unable to start independent lock-holder process.");
    }

    private static Process StartChildProcessRead(string directory, string resultPath)
    {
        string project = FindTestProjectPath();
        string configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent?.Name
            ?? throw new InvalidOperationException("Unable to determine the active test build configuration.");
        var start = new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add("test");
        start.ArgumentList.Add(project);
        start.ArgumentList.Add("--configuration");
        start.ArgumentList.Add(configuration);
        start.ArgumentList.Add("--no-build");
        start.ArgumentList.Add("--no-restore");
        start.ArgumentList.Add("--filter");
        start.ArgumentList.Add("FullyQualifiedName~ChildProcessReadWorker");
        start.Environment["CREATOR_PROJECT_PROCESS_DIR"] = directory;
        start.Environment["CREATOR_PROJECT_PROCESS_READ_RESULT"] = resultPath;
        return Process.Start(start)
            ?? throw new InvalidOperationException("Unable to start independent repository reader process.");
    }

    private static Process StartChildProcessCommit(string directory, string attempt, string resultPath)
    {
        string project = FindTestProjectPath();
        string configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent?.Name
            ?? throw new InvalidOperationException("Unable to determine the active test build configuration.");
        var start = new ProcessStartInfo("dotnet")
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };
        start.ArgumentList.Add("test");
        start.ArgumentList.Add(project);
        start.ArgumentList.Add("--configuration");
        start.ArgumentList.Add(configuration);
        start.ArgumentList.Add("--no-build");
        start.ArgumentList.Add("--no-restore");
        start.ArgumentList.Add("--filter");
        start.ArgumentList.Add("FullyQualifiedName~ChildProcessCommitWorker");
        start.Environment["CREATOR_PROJECT_PROCESS_DIR"] = directory;
        start.Environment["CREATOR_PROJECT_PROCESS_ATTEMPT"] = attempt;
        start.Environment["CREATOR_PROJECT_PROCESS_RESULT"] = resultPath;
        return Process.Start(start)
            ?? throw new InvalidOperationException("Unable to start independent repository writer process.");
    }

    private static string FindTestProjectPath()
    {
        for (DirectoryInfo? current = new(AppContext.BaseDirectory); current is not null; current = current.Parent)
        {
            string candidate = System.IO.Path.Combine(
                current.FullName, "CreatorNetwork.Contracts.Tests.csproj");
            if (File.Exists(candidate))
                return candidate;
        }

        throw new FileNotFoundException("Unable to locate the CreatorNetwork contract test project.");
    }

    [Fact]
    public async Task OwnerScopesAreIsolatedAndMissingAssetsDoNotRewriteHistory()
    {
        using var directory = new TemporaryDirectory();
        var assets = new AvailableAssets("asset:source");
        var repository = new FileCreatorProjectRepository(directory.Path, assets);
        await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:one", null, Revision("project:shared", 1, null, "asset:source")));

        Assert.Equal(CreatorProjectReadStatus.NotFound,
            (await repository.ReadAsync("owner:two", "project:shared")).Status);

        assets.Remove("asset:source");
        CreatorProjectReadResult incomplete = await repository.ReadAsync("owner:one", "project:shared");
        Assert.Equal(CreatorProjectReadStatus.Incomplete, incomplete.Status);
        Assert.Contains("asset:source", incomplete.MissingAssetIds);
        Assert.Single(incomplete.Revisions);
        Assert.Equal(1L, incomplete.HeadRevision);
    }

    [Fact]
    public async Task ReusingAttemptIdWithDifferentContentConflictsWithoutAdvancingHistory()
    {
        using var directory = new TemporaryDirectory();
        var repository = new FileCreatorProjectRepository(directory.Path, new AvailableAssets("asset:source", "asset:other"));
        await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:one", null, Revision("project:one", 1, null, "asset:source")));

        CreatorProjectCommitResult conflict = await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:one", null, Revision("project:one", 1, null, "asset:other")));

        Assert.Equal(CreatorProjectCommitStatus.Conflict, conflict.Status);
        Assert.Single((await repository.ReadAsync("owner:one", "project:one")).Revisions);
    }

    [Fact]
    public async Task CorruptStoredAggregateFailsClosedAndIsNotSilentlyRepaired()
    {
        using var directory = new TemporaryDirectory();
        var repository = new FileCreatorProjectRepository(directory.Path, new AvailableAssets("asset:source"));
        await repository.CommitAsync(new CreatorProjectCommitRequest(
            "owner:one", "attempt:one", null, Revision("project:one", 1, null, "asset:source")));
        string aggregate = Directory.GetFiles(directory.Path, "*.project.json").Single();
        await File.WriteAllTextAsync(aggregate, "{ definitely not json");

        await Assert.ThrowsAsync<InvalidDataException>(() => repository.ReadAsync("owner:one", "project:one"));
        Assert.Equal("{ definitely not json", await File.ReadAllTextAsync(aggregate));
    }

    private static CreatorProjectRevision Revision(string id, long number, long? parent, string assetId) =>
        new(CreatorProjectRevision.CurrentSchema, id, new CreatorIdentity("creator:assertion"),
            "Creator project", number, parent, DateTimeOffset.UtcNow,
            new[] { new ContentReference(assetId, "text/plain") });

    private sealed class AvailableAssets(params string[] available) : ICreatorProjectAssetAvailability
    {
        private readonly HashSet<string> _available = new(available, StringComparer.Ordinal);

        public Task<IReadOnlyList<string>> FindMissingAssetsAsync(
            IReadOnlyList<ContentReference> assets, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IReadOnlyList<string> missing = assets.Select(asset => asset.Id)
                .Where(id => !_available.Contains(id)).Distinct(StringComparer.Ordinal).ToArray();
            return Task.FromResult(missing);
        }

        public void Remove(string assetId) => _available.Remove(assetId);
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "creator-project-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
    }
}
