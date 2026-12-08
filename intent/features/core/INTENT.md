# Core intent

- **Scope:** core area, the `Lightr` library (`src/Lightr/Lightr/**`)
- **Inherits:** organization, lightr
- **Status:** active

## LTR-CORE-01 — Fix upstream defects in the overlay

Known upstream schema defects are corrected by the build-time overlay, never by hand-editing the downloaded OpenAPI document or the generated client.

- **Strength:** SHOULD
- **Refines:** LTR-GEN
- **Rationale:** A refresh of the upstream document must stay a no-manual-step operation.
- **Details:** [DEVELOPMENT.md](../../../DEVELOPMENT.md#openapi-document)

## LTR-CORE-02 — Stay below the server limit and wait it out

The rate limiter defaults to a permit limit below the server's, delays requests when the window is full, and retries a short `429` once.

- **Strength:** SHOULD
- **Refines:** LTR-RATE
- **Rationale:** Delaying a request is cheaper for the consumer than failing it.
- **Details:** [README.md](../../../README.md#rate-limits)
