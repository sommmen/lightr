# lightr

[![NuGet](https://img.shields.io/nuget/v/Lightr)](https://www.nuget.org/packages/Lightr)
[![CI](https://github.com/sommmen/lightr/actions/workflows/build-ci.yml/badge.svg)](https://github.com/sommmen/lightr/actions/workflows/build-ci.yml)

C# client for the [Lightr](https://lightr.nl/) API, a SAAS that sends handwritten cards.

The client is generated from Lightr's OpenAPI document, so it follows the upstream API. It registers through `IHttpClientFactory` with one call and ships a rate limiter that keeps requests inside Lightr's 120 requests per minute.

**Status:** stable `1.x` NuGet package; the version is computed from `version.json` (currently the `1.7` line).

## Quickstart

Install the package:

```powershell
dotnet add package Lightr
```

Register `ILightrClient` with your API key:

```csharp
services.AddLightr("my-token");
```

Or read the key from configuration at resolve time:

```csharp
services
    .AddLightr((provider, options) =>
    {
        var token = provider.GetRequiredService<IConfiguration>()["ApiKey"]!;
        options.UseToken(token);
    });
```

Then inject the client:

```csharp
public class MyAwesomeApp
{
    private readonly ILightrClient _lightrClient;

    public MyAwesomeApp(ILightrClient lightrClient)
    {
        _lightrClient = lightrClient;
    }

    public async Task MyBusinessMethod(CancellationToken cancellationToken = default)
    {
        await _lightrClient.MeAsync(cancellationToken);
    }
}
```

[Samples](samples/README.md) cover the account lookup, creating an order with receivers, and the rate limiter.

## Requirements

- A Lightr API key, created at https://app.lightr.nl/dashboard/api-tokens.
- A project targeting .NET Standard 2.1 or later (the library targets `netstandard2.1`).
- To build the repository: the .NET 10 SDK pinned in [global.json](global.json).

## Rate limits

A `LightrRateLimitedHandler` is added by default which handles the rate limits of the API.
One sliding-window limiter is shared per registration (so it survives `IHttpClientFactory` handler rotation) and
requests are delayed when the limit is reached. It defaults to 100 requests per 60 seconds, below the server's 120 per
minute. A server `429` with a `Retry-After` of at most 60 seconds is waited out and retried once.

```csharp
services.Configure<LightrRateLimitOptions>(o =>
{
    o.PermitLimit = 100;
    o.Window = TimeSpan.FromSeconds(60);
    o.QueueLimit = 120;
    o.MaxRetryAfter = TimeSpan.FromSeconds(60); // TimeSpan.Zero disables the 429 retry
});
```

## Limitations

- The client is generated from the upstream OpenAPI document and mirrors its names, so some method names are generic (for example `PresetsGETAsync`). Known upstream schema defects are corrected by an overlay at build time. The client is generated with NSwag rather than Kiota on purpose; see [Generated client](DEVELOPMENT.md#generated-client).
- Rate limiting is per service registration, not shared across processes.

## Versioning and releasing

Versions are computed by [Nerdbank.GitVersioning](https://github.com/dotnet/Nerdbank.GitVersioning) from `version.json`: `<major>.<minor>` comes from the file and the patch is the git height since that value last changed. Builds from `main` and from tags named `X.Y.Z` (no `v` prefix) are public versions; every other ref gets a `-g<sha>` prerelease suffix. CI and the deploy workflow therefore check out the full history (`fetch-depth: 0`).

To release, publish a GitHub release on a tag that matches the version `nbgv get-version -v NuGetPackageVersion` prints for the commit on `main` (for example `1.7.1`). The `deploy` workflow builds that tag and pushes the package to nuget.org and GitHub Packages. To start a new minor or major line, bump `version` in `version.json`.

## Where next

- [Development guide](DEVELOPMENT.md): build, test, refresh the OpenAPI document and contribute.
- [Samples](samples/README.md): runnable examples.
- [Renovate](docs/Renovate/Renovate.md): how dependency updates are triggered and automerged.

## License

The source is licensed under [Apache-2.0](LICENSE). The official binaries, including the NuGet package, are covered by the Open Source Maintenance Fee EULA in [OSMFEULA.txt](OSMFEULA.txt).