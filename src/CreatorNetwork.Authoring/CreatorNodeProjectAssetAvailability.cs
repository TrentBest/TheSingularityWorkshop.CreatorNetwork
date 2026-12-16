using System.Net;
using CreatorNetwork.Contracts;

namespace CreatorNetwork.Authoring;

/// <summary>
/// Local Creator Node adapter for the project repository's finalized-asset availability port.
/// It verifies exact bytes and SHA-256 through the loopback Node client; it is not an
/// authentication system, remote multi-tenant provider, or production trust boundary.
/// </summary>
public sealed class CreatorNodeProjectAssetAvailability : ICreatorProjectAssetAvailability
{
    private readonly CreatorNodeClient _node;

    public CreatorNodeProjectAssetAvailability(CreatorNodeClient node)
    {
        _node = node ?? throw new ArgumentNullException(nameof(node));
    }

    /// <summary>
    /// Returns asset IDs that are absent, lack finalized integrity metadata, or fail
    /// byte-count/digest verification. Provider authorization and service failures other
    /// than a definitive 404 are allowed to propagate so a caller cannot mistake an
    /// unavailable provider for a missing asset.
    /// </summary>
    public async Task<IReadOnlyList<string>> FindMissingAssetsAsync(
        IReadOnlyList<ContentReference> assets,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(assets);

        var missing = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (ContentReference asset in assets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ArgumentNullException.ThrowIfNull(asset);

            if (string.IsNullOrWhiteSpace(asset.Id))
                throw new ArgumentException("Every asset reference must have a stable identifier.", nameof(assets));

            if (!seen.Add(asset.Id))
                continue;

            // A location hint is never used as an origin. The local Node client requires
            // a finalized byte length and SHA-256 before it will verify an artifact.
            if (!asset.LengthBytes.HasValue || string.IsNullOrWhiteSpace(asset.Sha256))
            {
                missing.Add(asset.Id);
                continue;
            }

            try
            {
                await _node.DownloadVerifiedAsync(asset, Stream.Null, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.NotFound)
            {
                missing.Add(asset.Id);
            }
            catch (InvalidDataException)
            {
                missing.Add(asset.Id);
            }
            catch (ArgumentException)
            {
                missing.Add(asset.Id);
            }
        }

        return Array.AsReadOnly(missing.ToArray());
    }
}
