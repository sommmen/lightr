# Development

How to set up, run and contribute to lightr. Work to be done is tracked in this
repository's GitHub issues.

## Prerequisites

- The .NET SDK pinned in [global.json](global.json) (10.0.404, rolling forward
  to a newer feature band). CI installs it with `global-json-file`.
- Repository-local tools from [dotnet-tools.json](dotnet-tools.json)
  (`dotnet-openapi` and `clio`).

## Setup

```powershell
dotnet tool restore
dotnet restore
```

## Build and test

```powershell
dotnet build --no-restore -c Release
dotnet test --solution lightr.Tests.Unit.slnf --no-build -c Release
```

Build output goes to the git-ignored `.a/` folder (`UseArtifactsOutput` in
[Directory.Build.props](Directory.Build.props)): `.a/bin/<Project>/<config>` and
`.a/obj/<Project>/<config>`, with the configuration in lower case. Delete `.a`
for a clean build. The solution is [lightr.slnx](lightr.slnx).

`lightr.Tests.Unit.slnf` selects the test project and the projects it needs; CI runs it the same way. The tests
replay recorded WireMock.Net mappings, so they count as unit tests.

## OpenAPI document

The library is generated from the upstream OpenAPI document, which is checked in as
`src/Lightr/Lightr/OpenAPIs/docs.json`. To refresh it:

```powershell
.\scripts\Refresh-OpenApi.ps1
dotnet build
```

The build applies `schema-corrections.overlay.yaml` before NSwag generates the client. The overlay corrects known
upstream schema defects, so the downloaded document needs no manual post-processing.

`scripts/Refresh-OpenApi.ps1` is the repository's only PowerShell script and a thin wrapper around `dotnet-openapi`, so it has no
Pester suite, PSScriptAnalyzer settings or CI job. Add them when the script grows logic of its own.

## Samples

See [samples/README.md](samples/README.md) for the runnable samples and the commands that need an API key.

## Environment

The sample app's `me` and `order` commands read an `ApiKey` from user secrets
(`dotnet user-secrets set "ApiKey" "..." --project samples/SampleLightrApp`); the tests replay recorded mappings
and need no credentials.

## Contributing

Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) for
every commit message and pull request title. Open an issue before starting
substantial work.

Resolve a review thread only after replying with the commit that fixed it or the reason it was declined; the `ci`
check fails while a thread on the current diff is unresolved.