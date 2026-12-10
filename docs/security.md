# Security model

This document complements the root [security policy](../SECURITY.md).

## Trust boundaries

The collector trusts the host file system and its own configuration directory. It receives untrusted manifests and tar layers from the registry, it receives account credentials from the orchestrator, and it launches the extracted image as a child process. The extracted program is an external publisher-controlled component.

## Mitigations

- Registry and orchestrator communication uses HTTPS and bearer authentication.
- Manifest payloads are bounded.
- Archive paths are canonicalised and checked against the runtime root.
- Extraction limits the total bytes, the entry count, and the compression ratio.
- Relative symbolic links are checked against the root; absolute guest links are retained inside the extracted file system.
- The collector does not require superuser access.
- The settings file lives in the operator-chosen directory and should be permission-restricted.
- Child-process output is logged, but the password and the API key must not be emitted.

See `ImageExtractor`, `RegistryClient`, `RuntimePlanBuilder`, and `NativeRuntimeExecutor` before changing the corresponding boundary.

## Automated scanning

The `security.yml` workflow checks for vulnerable packages and runs CodeQL analysis on pushes, pull requests, and a weekly schedule, publishing results to GitHub code scanning. See the root [security policy](../SECURITY.md) for the full statement.
