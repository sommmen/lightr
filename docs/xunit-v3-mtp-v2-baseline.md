# Test stack baseline: xUnit v3 on Microsoft Testing Platform v2

Status: **compliant**, with one version ahead of the estate target (see the table).
This repository already matches the estate-wide standard, so this document records
the verified baseline rather than a migration.

This follows the estate-wide xUnit v3 on Microsoft Testing Platform v2 standard.

## 1. Current state

Single test project: `samples/SampleLightrApp.Tests.Unit/SampleLightrApp.Tests.Unit.csproj`,
targeting `net10.0` only. Package versions are managed centrally in
`Directory.Packages.props`, so the test project carries no version numbers.

| Concern | Current value | Target | Verdict |
|---|---|---|---|
| Framework + runner | `xunit.v3.mtp-v2` **4.0.3** (`Directory.Packages.props`) | `xunit.v3.mtp-v2` 4.0.1 | ✅ (newer patch) |
| `OutputType` | `Exe` | `Exe` | ✅ |
| `TestingPlatformDotnetTestSupport` | `true` | `true` | ✅ |
| VSTest remnants | none | none | ✅ |
| CI reporting | `Microsoft.Testing.Extensions.GitHubActionsReport` **2.5.2** (`Directory.Packages.props`) | 2.4.1 (estate doc, not yet updated) | ⚠️ ahead of target |
| HTTP stubbing | `WireMock.Net` 2.35.0 (`Directory.Packages.props`) | repository choice | ✅ |
| Runner selection | `global.json` `test.runner` = `Microsoft.Testing.Platform` | `test.runner` block | ✅ |
| Warnings | `TreatWarningsAsErrors` = `true` (root `Directory.Build.props`) | repository choice | ✅ |

CI already uses the MTP reporting flag: both `.github/workflows/build-ci.yml` and
`.github/workflows/deploy.yml` run `dotnet test --solution lightr.Tests.Unit.slnf ... --report-gh`.
The `lightr.Tests.Unit.slnf` solution filter selects the test project and the library
it references.

## 2. Remaining work

None. The two items this section tracked are done:

- The reporting extension is pinned to 2.5.2 in `Directory.Packages.props`, the
  only place it is versioned.
- `global.json` at the repository root declares the SDK (`10.0.404`, `latestFeature`
  roll-forward) and the test runner (`Microsoft.Testing.Platform`). CI installs
  the pinned SDK through `global-json-file`.

The SDK pin does not change target frameworks: the library,
`src/Lightr/Lightr/Lightr.csproj`, targets `netstandard2.1` only, and the test
project targets `net10.0`.

## 3. Verification

```powershell
dotnet tool restore
dotnet restore
dotnet build --no-restore --configuration Release
dotnet test --solution lightr.Tests.Unit.slnf --no-build --no-restore --configuration Release --report-gh
```

These are the steps of the `build` job in `.github/workflows/build-ci.yml`. Record the
test count before and after a change to this stack; a packaging-only change must not
alter the number of tests discovered.
