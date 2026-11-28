# Development

How to set up, run and contribute to lightr. Work to be done is tracked in this
repository's GitHub issues; the open items listed under [Todo](#todo) predate
that and should move there.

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
dotnet test --no-build -c Release
```

Build output goes to the git-ignored `.a/` folder (`UseArtifactsOutput` in
[Directory.Build.props](Directory.Build.props)): `.a/bin/<Project>/<config>` and
`.a/obj/<Project>/<config>`, with the configuration in lower case. Delete `.a`
for a clean build. The solution is [lightr.slnx](lightr.slnx).

To refresh the checked-in OpenAPI document, see the README.

## Environment

The sample app reads an `ApiKey` from user secrets
(`dotnet user-secrets set "ApiKey" "..."`); the tests replay recorded mappings
and need no credentials.

## Contributing

Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) for
every commit message and pull request title. Open an issue before starting
substantial work.

## Todo

- [ ] Rename the CI job to `ci` (and update the README badge if the workflow
  file is renamed) after the `main-rs` ruleset requires `ci` instead of
  `build`; update the `renovate.json` rule descriptions that mention the
  required `build` check in the same change.
- [ ] Decide whether to enable `TreatWarningsAsErrors`, including how to handle
  the transitive `NU1902` advisory (`Microsoft.AspNetCore.WebUtilities` via
  WireMock.Net in the sample projects).
- [ ] Refresh [docs/xunit-v3-mtp-v2-baseline.md](docs/xunit-v3-mtp-v2-baseline.md);
  it still lists older xunit/GitHubActionsReport versions and no `global.json`.