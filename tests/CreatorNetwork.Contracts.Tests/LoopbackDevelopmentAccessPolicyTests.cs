using System.Net;
using CreatorNetwork.Node;
using Microsoft.AspNetCore.Http;
using Xunit;

namespace CreatorNetwork.Contracts.Tests;

/// <summary>
/// Locks down the deliberately narrow default access policy: the development node
/// trusts the transport peer address only, never forwarded client-supplied headers.
/// </summary>
public sealed class LoopbackDevelopmentAccessPolicyTests
{
    [Theory]
    [InlineData("127.0.0.1", true)]
    [InlineData("::1", true)]
    [InlineData("192.0.2.10", false)]
    [InlineData("2001:db8::10", false)]
    public async Task EveryResourceDecisionDependsOnlyOnLoopbackPeerAddress(
        string? address, bool expected)
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = address is null ? null : IPAddress.Parse(address);
        var policy = new LoopbackDevelopmentAccessPolicy();

        Assert.Equal(expected, await policy.CanReadPublicationAsync(
            context, "publication:policy-test", CancellationToken.None));
        Assert.Equal(expected, await policy.CanWritePublicationAsync(
            context, null!, CancellationToken.None));
        Assert.Equal(expected, await policy.CanReadAssetAsync(
            context, "asset:policy-test", CancellationToken.None));
        Assert.Equal(expected, await policy.CanWriteAssetAsync(
            context, "asset:policy-test", CancellationToken.None));
    }

    [Fact]
    public async Task ForwardedHeadersCannotTurnRemotePeerIntoLoopback()
    {
        var context = new DefaultHttpContext();
        context.Connection.RemoteIpAddress = IPAddress.Parse("192.0.2.10");
        context.Request.Headers["X-Forwarded-For"] = "127.0.0.1";
        context.Request.Headers["Forwarded"] = "for=127.0.0.1";
        var policy = new LoopbackDevelopmentAccessPolicy();

        Assert.False(await policy.CanReadPublicationAsync(
            context, "publication:spoofed-peer", CancellationToken.None));
        Assert.False(await policy.CanWritePublicationAsync(
            context, null!, CancellationToken.None));
        Assert.False(await policy.CanReadAssetAsync(
            context, "asset:spoofed-peer", CancellationToken.None));
        Assert.False(await policy.CanWriteAssetAsync(
            context, "asset:spoofed-peer", CancellationToken.None));
    }

    [Fact]
    public async Task MissingPeerAddressFailsClosed()
    {
        var context = new DefaultHttpContext();
        var policy = new LoopbackDevelopmentAccessPolicy();

        Assert.False(await policy.CanReadPublicationAsync(
            context, "publication:unknown-peer", CancellationToken.None));
        Assert.False(await policy.CanWritePublicationAsync(
            context, null!, CancellationToken.None));
        Assert.False(await policy.CanReadAssetAsync(
            context, "asset:unknown-peer", CancellationToken.None));
        Assert.False(await policy.CanWriteAssetAsync(
            context, "asset:unknown-peer", CancellationToken.None));
    }
}
