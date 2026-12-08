# Sample intent

- **Scope:** sample area, `samples/**` (`SampleLightrApp` and its unit tests)
- **Inherits:** organization, lightr
- **Status:** active

## LTR-SMP-01 — Samples show usage and run offline where possible

The sample app demonstrates the client through documented commands, and at least one command runs against a local stub with no API key.

- **Strength:** SHOULD
- **Refines:** ORG-EVAL
- **Rationale:** A reader should assess the client without a Lightr account.
- **Details:** [samples/README.md](../../../samples/README.md)

## LTR-SMP-02 — Tests replay sanitised recordings

Unit tests replay sanitised recorded mappings instead of calling the live API, so they need no credentials and leak no secrets.

- **Strength:** SHOULD
- **Rationale:** Deterministic, credential-free tests can run in CI and on any contributor machine.
- **Details:** [DEVELOPMENT.md](../../../DEVELOPMENT.md#build-and-test)
