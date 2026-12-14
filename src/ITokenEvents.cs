// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;

namespace Microsoft.Azure.StackExchangeRedis;

/// <summary>
/// Events raised to notify Redis client applications about authentication token management operations.
/// </summary>
public interface ITokenEvents
{
    /// <summary>
    /// Raised when an authentication token is refreshed.
    /// The TokenResult argument passed to handler contains the token and its expiry.
    /// </summary>
    event EventHandler<TokenResult>? TokenRefreshed;

    /// <summary>
    /// Raised when an attempt to refresh an authentication token fails.
    /// </summary>
    event EventHandler<TokenRefreshFailedEventArgs>? TokenRefreshFailed;

    /// <summary>
    /// Raised when the connections of a Redis client (<c>ConnectionMultiplexer</c>) are re-authenticated with a new token.
    /// The string argument passed to subscribers is the <c>ClientName</c> of the <c>ConnectionMultiplexer</c> that was re-authenticated.
    /// </summary>
    event EventHandler<string>? ConnectionReauthenticated;

    /// <summary>
    /// Raised when an attempt to re-authenticate the connections of a Redis client (<c>ConnectionMultiplexer</c>) fails.
    /// </summary>
    event EventHandler<ConnectionReauthenticationFailedEventArgs>? ConnectionReauthenticationFailed;
}

/// <summary>
/// Contains information about a token refresh failure.
/// </summary>
public class TokenRefreshFailedEventArgs : EventArgs
{
    internal TokenRefreshFailedEventArgs(Exception? exception, DateTime? expiry)
    {
        Exception = exception;
        Expiry = expiry;
    }

    /// <summary>
    /// Gets the exception if available (this can be null).
    /// </summary>
    public Exception? Exception { get; }

    /// <summary>
    /// When token expires.
    /// </summary>
    public DateTime? Expiry { get; }
}

/// <summary>
/// Contains information about a failure to re-authenticate the connections of a Redis client (<c>ConnectionMultiplexer</c>).
/// </summary>
public class ConnectionReauthenticationFailedEventArgs : EventArgs
{
    internal ConnectionReauthenticationFailedEventArgs(Exception? exception, string clientName)
    {
        Exception = exception;
        ClientName = clientName;
    }

    /// <summary>
    /// Gets the exception if available (this can be null).
    /// </summary>
    public Exception? Exception { get; }

    /// <summary>
    /// The <c>ClientName</c> of the <c>ConnectionMultiplexer</c> that failed to re-authenticate.
    /// </summary>
    public string? ClientName { get; }
}
