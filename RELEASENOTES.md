# Release Notes

## Unreleased
  
## 4.1.0
- Update referenced package versions to get important fixes in dependencies ([#112](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/112), [#113](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/113) by philon-msft)

## 4.0.0
- WARNING: Breaking changes:
  - `AzureCacheOptions` type renamed to `AuthenticationOptions`
  - `IAzureCacheTokenEvents` type renamed to `ITokenEvents`
  - Log category renamed from `Microsoft.Azure.StackExchangeRedis.AzureCacheOptionsProviderWithToken` to `Microsoft.Azure.StackExchangeRedis.TokenManager`
  - Removed obsolete `AzureCacheOptions.ThrowOnTokenRefreshFailure` field
  - The string passed to `ITokenEvents.ConnectionReauthenticated` handlers is now the `ClientName` of the re-authenticated `ConnectionMultiplexer` instead of a server endpoint
  - `ConnectionReauthenticationFailedEventArgs.Endpoint` property renamed to `ClientName`, and identifies the `ConnectionMultiplexer` that failed to re-authenticate
- Improve handling of connections to Azure Managed Redis resources (as opposed to legacy Azure Cache for Redis) to apply AMR-specific connection defaults from StackExchange.Redis ([#100 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/100))
- Reference new v3.4.35 of StackExchange.Redis, which [changes](https://github.com/StackExchange/StackExchange.Redis/pull/3067) default behavior on Azure Managed Redis to use RESP3 and avoid unnecessary pub/sub connections
- Fix [#95](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/95) to prevent deadlocks in ASP.NET
- Add explicit .NET 8.0 and 10.0 targets
- Update dependency package versions ([#99 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/99))
- Re-authenticate connections using the new `ReauthenticateAsync()` method in StackExchange.Redis v3.5.0 ([StackExchange.Redis#3373](https://github.com/seredis/StackExchange.Redis/pull/3373)), so pub/sub connections are re-authenticated with fresh tokens too. RESP2 subscription connections with active subscriptions are proactively reconnected with a fresh token (using `ReauthenticateOptions.AllowReconnect`) rather than waiting for the server to close them when their token expires ([#108 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/108))
- Fix [#105](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/105) in `TokenManager` ([#106 by bradwestness](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/106)):
  - Skip the retry backoff delay after the final failed token acquisition attempt
  - Avoid leaving partially-updated token state when `AuthenticationOptions.GetUserName` throws
  - Exceptions thrown by `ITokenEvents` handlers are now logged as errors instead of being silently swallowed
- Fix [#103](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/103): race condition that could leave the token refresh heartbeat stopped while connections are still managed, if a connection was released at the same time as a new one was established (based on [#104 by bradwestness](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/104))

## 3.3.1
- Get additional logging from the Microsoft Identity library ([#89 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/89))
- Update dependency package versions to get a fix for a vulnerability ([#88 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/88)) to address [#85](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/85)
- Add an ASP.NET sample for dependency injection with async initialization ([#87 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/87)) to address [#86](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/86)

## 3.3.0
- Fix [#69](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/69), [#70](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/70): Improve token refresh resilience and add logging ([#82 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/82))
- Update dependency package versions ([#81 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/81))

## 3.2.1
- Update dependency package versions to get a fix for a vulnerability (see https://github.com/dotnet/announcements/issues/329) ([#73 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/73))
- Minor improvements to sample app logging and comments ([#72 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/72))

## 3.2.0
- Resolve [#60](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/60): Add support for overriding the Redis scope/audience to address ([#67 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/67))
- Update to latest .NET SDK and dependencies ([#66 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/66))

## 3.1.0
- Fix [#51](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/51): Preserve user name for re-authentication ([#52 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/52))
- Fix [#39](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/39): Enable Source Link and Central Package Management ([#54 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/54))

## 3.0.0
- Fix [#17](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/17): Eliminate the need to specify a principalId/objectId/userName ([#48 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/48))
- Add support for Subject Name + Issuer (SNI) certificate authentication ([#46 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/46))
- Update dependency package versions ([#47 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/47))

## 2.0.0
- Fix [#2](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/2), [#25](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/25): Add TokenCredential/DefaultAzureCredential support ([#10 by lsannicolas](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/10))
- Fix [#13](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/13), [#20](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/20), [#22](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/22): Support for certificates and sovereign clouds with Service Principal authentication ([#33 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/33))
- Fix [#4](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/4): Enable strong name signing ([#31 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/31))
- Fix [#6](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/6), [#15](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/15), [#18](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/18), [#34](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/issues/34): Upgrade Microsoft.Identity.Client package reference ([#7 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/7))
- Dynamic token refresh margin ([#3 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/3))
- Upgrade PackageReferences to latest ([#30 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/30))
- Update 'AAD' terminology to 'Microsoft Entra ID' ([#29 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/29))
- Link to Azure identity objects documentation ([#24 by sebastienros](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/24))
- Remove unnecessary await in README ([#21 by eerhardt](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/21))

## 1.1.0
- AAD (Microsoft Entra ID) Support ([#1 by philon-msft](https://github.com/Azure/Microsoft.Azure.StackExchangeRedis/pull/1))
