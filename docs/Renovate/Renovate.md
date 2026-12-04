# Renovate

Dependency updates are opened and automerged by a self-hosted Renovate run,
defined in [.github/workflows/renovate.yml](../../.github/workflows/renovate.yml).
The configuration is split across two files:

- [renovate-config.json](../../renovate-config.json) is the runner config passed
  to the action via `configurationFile:`. It names the platform and the
  repository (`sommmen/lightr`).
- [renovate.json](../../renovate.json) holds the rules: the presets
  (`config:recommended`, `:semanticCommits`), the release-age gate, and the
  `packageRules` that decide what automerges.

## Authentication

Renovate authenticates as the `sommmen-renovate` GitHub App, installed on this
repository. The workflow mints a short-lived installation token with
`actions/create-github-app-token` and passes it to the action as `token:`. Two
repository settings feed that step:

- `RENOVATE_APP_CLIENT_ID`: an Actions **variable** holding the App's client ID.
- `RENOVATE_APP_PRIVATE_KEY`: an Actions **secret** holding the App's private key.

An App token (not the default `GITHUB_TOKEN`) lets automerge trigger further
workflow runs, such as the required `build` and `ci` checks.
`ignorePrAuthor: true` in [renovate-config.json](../../renovate-config.json) lets
the App adopt open Renovate PRs that were created by a different user.

The workflow's own `GITHUB_TOKEN` is limited to `contents: read` and
`packages: read` (kept so the repository is ready for a private feed). Nothing in
the workflow needs more. A missing variable or secret fails the token step, and
so the run.

### HostRules

None are configured. nuget.org is the only package source
([nuget.config](../../nuget.config)), and Renovate reads it without credentials.
Add a `hostRules` entry only if a package starts coming from a private or
organisation feed.

### Validating the config

Run this from the repository root after editing either config file:

```powershell
npx --yes --package renovate -- renovate-config-validator renovate.json renovate-config.json
```

## Workflow triggers

The workflow runs on three triggers:

- **Schedule:** daily at 08:00 UTC (`cron: "0 8 * * *"`).
- **`workflow_dispatch`:** a manual run from the Actions tab.
- **Push to `main`** touching one of these paths:
  - `renovate.json` and `renovate-config.json`, so a rule or runner change takes
    effect immediately rather than at the next scheduled run.
  - `.github/workflows/renovate.yml`, so a change to the workflow is exercised
    straight away.
  - `**/dotnet-tools.json`, the local tools manifest (`dotnet-openapi`, `clio`).
  - `Directory.Packages.props`, the Central Package Management file. Once a
    dependency PR merges, every other open one is a commit behind `main`. The
    push trigger lets Renovate rebase them immediately instead of leaving them
    conflicted until the next scheduled run.

Keep this path list in step with the config. A rule change in `renovate.json`
does not trigger a run unless `renovate.json` is in the list.

### Concurrency

```yaml
concurrency:
  group: renovate
  cancel-in-progress: false
```

Renovate mutates branches, and the push trigger makes overlapping runs likely.
A run already in progress may predate the merge that queued the next one, so
cancelling it could drop the rebase that was wanted. Runs queue instead.

## Automerge rules

Automerge is decided entirely by `packageRules` in `renovate.json`. Every rule
carries a `description` giving its reason. The current rules:

| Rule | Automerges |
|---|---|
| `renovatebot/github-action` (Renovate's own action) | All update types |
| Test infrastructure: `xunit*`, `Microsoft.NET.Test.*`, `Microsoft.Testing.*`, `NSubstitute*`, `AutoFixture*`, `coverlet*` | All update types, including majors |
| Build-time SDKs: `DotNet.ReproducibleBuilds*`, `Microsoft.SourceLink.*` | All update types |
| `WireMock.Net*` (sample app and tests only) | Minor and patch only |
| Generators: `NSwag.*`, `BinkyLabs.OpenApi.Overlays*` | Minor and patch only |
| .NET servicing: `Microsoft.Extensions.*`, `System.Threading.RateLimiting`, `Microsoft.dotnet-openapi` | Minor and patch only |
| `dotnet-sdk` (`global.json`) | Minor and patch only |

Two exclusions are deliberate:

- **`Nerdbank.GitVersioning`** is not automerged, because it determines
  published version numbers.
- **Other shipped runtime dependencies** (for example `Newtonsoft.Json`) match no
  automerge rule, so they need a human to merge.

All updates also wait seven days (`minimumReleaseAge: "7 days"`) before a PR is
opened.

Automerge only merges a PR once its required checks pass, and GitHub's
auto-merge feature must be enabled on the repository for that to happen. Renovate
merges through the API once the checks are green.

- <https://docs.renovatebot.com/key-concepts/automerge/>

## Troubleshooting

### Run fails before any PR is opened



### Dependency PRs are not rebased after a merge

Check that the merged change touched a path listed under
[Workflow triggers](#workflow-triggers). A manifest that is not on that list (for
example a new `*.csproj` that adds a package) does not trigger a run until the
next scheduled one. Run the workflow manually with `workflow_dispatch` to pick
it up sooner.

### Config change has no effect

Run the validator above first. Then trigger the workflow with
`workflow_dispatch`, since a config edit that does not match a path filter will
not start a run on its own.

For the full decision trail, uncomment `LOG_LEVEL: "debug"` in the action's
`env:` block for one run. Re-comment it before merging.
