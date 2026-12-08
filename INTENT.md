# Lightr intent

- **Scope:** sommmen/lightr
- **Inherits:** [organization](https://github.com/sommmen/stallions/blob/main/intent/organization/INTENT.md)@aa10821c
- **Status:** active

Strategic intent for this repository. The organization intent applies unless an entry
here refines it or an accepted exception bends it. Feature intent lives in
[`intent/features/`](intent/features/). Managed with the `strategic-intent` skill.

## LTR-GEN — Follows the upstream API

The client is generated from Lightr's OpenAPI document and mirrors its names, so it tracks the upstream API rather than a hand-designed surface.

- **Strength:** SHOULD
- **Refines:** ORG-EVOL
- **Rationale:** Generation keeps the client in step with Lightr at low maintenance cost; generic method names are an accepted price.
- **Details:** [README.md](README.md#limitations)

## LTR-DI — One-call registration

Consumers register `ILightrClient` through `IHttpClientFactory` with a single `AddLightr` call and an API key.

- **Strength:** SHOULD
- **Refines:** ORG-OOB-01
- **Rationale:** Integration effort should not become a barrier to adoption.

## LTR-RATE — Respect the API's rate limit by default

The client keeps requests inside Lightr's 120 requests per minute without the consumer configuring anything.

- **Strength:** SHOULD
- **Refines:** ORG-OOB-02, ORG-FRUGAL
- **Rationale:** A consumer should not hit 429s or lose requests because they did not know the limit.
- **Details:** [README.md](README.md#rate-limits)

## LTR-COMPAT — Broad runtime reach, stable 1.x

The published library keeps targeting .NET Standard 2.1 so it stays usable from any later .NET project, and releases follow the computed `1.x` version line.

- **Strength:** SHOULD
- **Rationale:** Consumers range across .NET versions and a stable package should not force them to move.
- **Status:** proposed
