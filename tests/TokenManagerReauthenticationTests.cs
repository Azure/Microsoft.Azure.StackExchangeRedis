// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System.Collections.Concurrent;
using FakeItEasy;
using StackExchange.Redis;
using static Microsoft.Azure.StackExchangeRedis.Tests.TestHelpers;

namespace Microsoft.Azure.StackExchangeRedis.Tests;

[TestClass]
public class TokenManagerReauthenticationTests
{
    [TestMethod]
    public async Task Reauthenticate_ReauthenticatesMultiplexer_RaisesEvent_AndRecordsNewExpiry()
    {
        var (tokenManager, _) = await CreateAuthenticatedTokenManagerAsync();
        var multiplexer = CreateMultiplexer("client1");
        var connection = tokenManager.AddManagedConnection(multiplexer, DateTime.MinValue);
        var calls = tokenManager.FakeReauthentication(_ => Task.FromResult(2));
        var reauthenticated = new ConcurrentBag<(object? Sender, string ClientName)>();
        tokenManager.ConnectionReauthenticated += (s, e) => reauthenticated.Add((s, e));

        await tokenManager.EnsureAuthenticationAsync();

        Assert.AreSame(multiplexer, calls.Single());
        Assert.AreEqual(tokenManager._tokenExpiry, connection.TokenExpiry);
        var (sender, clientName) = reauthenticated.Single();
        Assert.AreSame(tokenManager, sender);
        Assert.AreEqual("client1", clientName);
    }

    [TestMethod]
    public async Task Reauthenticate_TokenManagerProvidesNewlyRefreshedTokenDuringReauthentication()
    {
        var options = CreateAuthenticationOptions();
        var (tokenManager, client) = await CreateAuthenticatedTokenManagerAsync(options, token: "old-token");
        var connection = tokenManager.AddManagedConnection(CreateMultiplexer(), tokenManager._tokenExpiry);
        options.ShouldTokenBeRefreshed = (_, _) => true;
        A.CallTo(() => client.GetTokenAsync(A<CancellationToken>._)).ReturnsLazily(() => CreateTokenResult("new-token", TimeSpan.FromHours(2)));
        // StackExchange.Redis sends AUTH with ConfigurationOptions.User and Password, which are supplied by the TokenManager
        (string? User, string? Password) credentials = default;
        tokenManager.FakeReauthentication(_ =>
        {
            credentials = (tokenManager.IdentityObjectId, tokenManager.Token);
            return Task.FromResult(1);
        });

        await tokenManager.EnsureAuthenticationAsync();

        Assert.AreEqual((TestUser, "new-token"), credentials);
        Assert.AreEqual(tokenManager._tokenExpiry, connection.TokenExpiry);
    }

    [TestMethod]
    public async Task Reauthenticate_SkipsConnectionsAlreadyUsingCurrentToken()
    {
        var (tokenManager, _) = await CreateAuthenticatedTokenManagerAsync();
        tokenManager.AddManagedConnection(CreateMultiplexer(), tokenManager._tokenExpiry);
        var calls = tokenManager.FakeReauthentication();

        await tokenManager.EnsureAuthenticationAsync();

        Assert.IsEmpty(calls);
    }

    [TestMethod]
    public async Task Reauthenticate_NoEstablishedConnections_RecordsNewExpiryWithoutRaisingEvent()
    {
        var (tokenManager, _) = await CreateAuthenticatedTokenManagerAsync();
        var connection = tokenManager.AddManagedConnection(CreateMultiplexer(), DateTime.MinValue);
        var calls = tokenManager.FakeReauthentication(_ => Task.FromResult(0));
        var reauthenticatedEvents = 0;
        tokenManager.ConnectionReauthenticated += (_, _) => Interlocked.Increment(ref reauthenticatedEvents);

        await tokenManager.EnsureAuthenticationAsync();

        Assert.HasCount(1, calls);
        // Connections that aren't established will authenticate with the current token when they reconnect
        Assert.AreEqual(tokenManager._tokenExpiry, connection.TokenExpiry);
        Assert.AreEqual(0, reauthenticatedEvents);
    }

    [TestMethod]
    public async Task Reauthenticate_Failure_RaisesFailedEventWithClientName_AndRetriesOnNextHeartbeat()
    {
        var (tokenManager, _) = await CreateAuthenticatedTokenManagerAsync();
        var multiplexer = CreateMultiplexer("client1");
        var connection = tokenManager.AddManagedConnection(multiplexer, DateTime.MinValue);
        var failure = new RedisException("AUTH timed out");
        var calls = tokenManager.FakeReauthentication(_ => Task.FromException<int>(failure));
        var failedEvents = new ConcurrentBag<(object? Sender, ConnectionReauthenticationFailedEventArgs Args)>();
        var reauthenticated = new ConcurrentBag<string>();
        tokenManager.ConnectionReauthenticationFailed += (s, e) => failedEvents.Add((s, e));
        tokenManager.ConnectionReauthenticated += (_, e) => reauthenticated.Add(e);

        await tokenManager.EnsureAuthenticationAsync();

        Assert.AreEqual(DateTime.MinValue, connection.TokenExpiry, "Expiry must not advance when re-authentication failed");
        Assert.AreEqual(1, tokenManager._connectionCount);
        var (sender, failed) = failedEvents.Single();
        Assert.AreSame(tokenManager, sender);
        Assert.AreSame(failure, failed.Exception);
        Assert.AreEqual("client1", failed.ClientName);
        Assert.IsEmpty(reauthenticated);

        // Next heartbeat succeeds
        tokenManager.FakeReauthentication();
        await tokenManager.EnsureAuthenticationAsync();

        Assert.AreEqual(tokenManager._tokenExpiry, connection.TokenExpiry);
        CollectionAssert.AreEqual(new[] { "client1" }, reauthenticated.ToArray());
        Assert.HasCount(1, failedEvents);
    }

    [TestMethod]
    public async Task Reauthenticate_FailureOfOneMultiplexer_DoesNotAffectOthers()
    {
        var (tokenManager, _) = await CreateAuthenticatedTokenManagerAsync();
        var healthy = CreateMultiplexer("healthy-client");
        var failing = CreateMultiplexer("failing-client");
        var healthyConnection = tokenManager.AddManagedConnection(healthy, DateTime.MinValue);
        var failingConnection = tokenManager.AddManagedConnection(failing, DateTime.MinValue);
        var calls = tokenManager.FakeReauthentication(m => ReferenceEquals(m, failing) ? Task.FromException<int>(new RedisException("failure")) : Task.FromResult(1));
        var failedEvents = new ConcurrentBag<ConnectionReauthenticationFailedEventArgs>();
        var reauthenticated = new ConcurrentBag<string>();
        tokenManager.ConnectionReauthenticationFailed += (_, e) => failedEvents.Add(e);
        tokenManager.ConnectionReauthenticated += (_, e) => reauthenticated.Add(e);

        await tokenManager.EnsureAuthenticationAsync();

        CollectionAssert.AreEquivalent(new[] { healthy, failing }, calls.ToArray());
        Assert.AreEqual(tokenManager._tokenExpiry, healthyConnection.TokenExpiry);
        Assert.AreEqual(DateTime.MinValue, failingConnection.TokenExpiry);
        CollectionAssert.AreEqual(new[] { "healthy-client" }, reauthenticated.ToArray());
        Assert.AreEqual("failing-client", failedEvents.Single().ClientName);
        Assert.AreEqual(2, tokenManager._connectionCount);
    }

    [TestMethod]
    public async Task Reauthenticate_DisposedMultiplexer_StopsManagingConnectionAndHeartbeat()
    {
        var (tokenManager, _) = await CreateAuthenticatedTokenManagerAsync();
        tokenManager.AddManagedConnection(CreateMultiplexer(), DateTime.MinValue);
        tokenManager.FakeReauthentication(_ => Task.FromException<int>(new ObjectDisposedException("multiplexer")));
        var timer = tokenManager._heartbeatTimer!;
        var failedEvents = 0;
        tokenManager.ConnectionReauthenticationFailed += (_, _) => Interlocked.Increment(ref failedEvents);

        await tokenManager.EnsureAuthenticationAsync();

        Assert.AreEqual(0, tokenManager._connectionCount);
        Assert.IsEmpty(tokenManager._connections);
        Assert.IsFalse(timer.Enabled);
        Assert.AreEqual(0, failedEvents);
    }

    [TestMethod]
    public async Task Reauthenticate_CollectedMultiplexer_StopsManagingConnection()
    {
        var (tokenManager, _) = await CreateAuthenticatedTokenManagerAsync();
        var released = tokenManager.AddManagedConnection(CreateMultiplexer("released"), DateTime.MinValue);
        var liveMultiplexer = CreateMultiplexer("live");
        var live = tokenManager.AddManagedConnection(liveMultiplexer, DateTime.MinValue);
        released.ConnectionMultiplexerReference.SetTarget(null!); // Simulate the app releasing the multiplexer and it being garbage collected
        var calls = tokenManager.FakeReauthentication();
        var timer = tokenManager._heartbeatTimer!;

        await tokenManager.EnsureAuthenticationAsync();

        Assert.AreEqual(1, tokenManager._connectionCount);
        Assert.AreSame(live, tokenManager._connections.Values.Single());
        Assert.AreEqual(tokenManager._tokenExpiry, live.TokenExpiry);
        Assert.AreSame(liveMultiplexer, calls.Single());
        Assert.IsTrue(timer.Enabled, "Heartbeat continues while connections remain");
        timer.Stop();
    }

    [TestMethod]
    public async Task Reauthenticate_HandlerExceptionsDoNotPreventReauthentication()
    {
        var (tokenManager, _) = await CreateAuthenticatedTokenManagerAsync();
        var connection = tokenManager.AddManagedConnection(CreateMultiplexer(), DateTime.MinValue);
        tokenManager.FakeReauthentication();
        tokenManager.ConnectionReauthenticated += (_, _) => throw new InvalidOperationException("handler failure");

        await tokenManager.EnsureAuthenticationAsync();

        Assert.AreEqual(tokenManager._tokenExpiry, connection.TokenExpiry);
    }

    [TestMethod]
    public async Task Reauthenticate_ByDefault_UsesStackExchangeRedisReauthenticateAsync()
    {
        var (tokenManager, _) = await CreateAuthenticatedTokenManagerAsync();
        var connection = tokenManager.AddManagedConnection(CreateMultiplexer(), DateTime.MinValue);
        ConnectionReauthenticationFailedEventArgs? failedArgs = null;
        tokenManager.ConnectionReauthenticationFailed += (_, e) => failedArgs = e;

        await tokenManager.EnsureAuthenticationAsync();

        // StackExchange.Redis's ReauthenticateAsync extension only supports the multiplexers it creates, so it rejects a faked multiplexer
        Assert.IsNotNull(failedArgs);
        Assert.IsInstanceOfType<NotSupportedException>(failedArgs.Exception);
        Assert.AreEqual(DateTime.MinValue, connection.TokenExpiry);
    }
}
