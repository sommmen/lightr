# Lightr samples

Runnable examples of the `Lightr` client, built against the library source in `src/`.

## Prerequisites

- The .NET SDK pinned in [global.json](../global.json).
- For `me` and `order`: a Lightr API key stored in user secrets, `dotnet user-secrets set "ApiKey" "..." --project samples/SampleLightrApp`.

## Quick start

```shell
dotnet run --project samples/SampleLightrApp -- rate-limit
```

```text
Sending 5 requests with a limit of 2 per 2 seconds.
  request 1 completed after 0,0s
  request 2 completed after 0,0s
  request 3 completed after 2,0s
  request 4 completed after 2,0s
  request 5 completed after 4,0s
```

Run a sample without arguments to list its commands, or `<command> --help` for
one command's usage.

## Samples

| Sample | Command | Shows | Needs |
| --- | --- | --- | --- |
| `SampleLightrApp` | `me` | `AddLightr(token)` and `ILightrClient.MeAsync` | API key |
| `SampleLightrApp` | `order` | Creating an order with receivers, then deleting it; records sanitised WireMock.Net mappings under `__admin/mappings` | API key |
| `SampleLightrApp` | `rate-limit` | `LightrRateLimitOptions` delaying requests against a local stub | Nothing |

`SampleLightrApp.Tests.Unit` replays the mappings in `SampleLightrApp.Tests.Unit/Fixtures/__admin`; see [DEVELOPMENT.md](../DEVELOPMENT.md).

## Where next

- [Development guide](../DEVELOPMENT.md): build, test and contribute.
