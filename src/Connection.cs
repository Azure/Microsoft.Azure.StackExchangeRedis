// Copyright (c) Microsoft Corporation. All rights reserved.
// Licensed under the MIT License.

using System;
using StackExchange.Redis;

namespace Microsoft.Azure.StackExchangeRedis;

internal class Connection
{
    internal WeakReference<IConnectionMultiplexer> ConnectionMultiplexerReference { get; }

    // The expiry of the last token that was used to successfully re-authenticate the connections in this multiplexer
    internal DateTime TokenExpiry;

    internal Connection(IConnectionMultiplexer connectionMultiplexer, DateTime tokenExpiry)
    {
        ConnectionMultiplexerReference = new(connectionMultiplexer);
        TokenExpiry = tokenExpiry;
    }

}
