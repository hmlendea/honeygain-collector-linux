# Documentation index

HoneyGain Collector Linux is a .NET console application that obtains the configured HoneyGain account from the gatherers orchestrator, resolves the matching Docker image, extracts it into local storage, and supervises the extracted program as a native Linux process.

## Start here

- [Quick start](./quick-start.md) for operators and first-time contributors.
- [Repository overview](./repository-overview.md) for scope and entry points.
- [Architecture](./architecture.md) for component boundaries and runtime topology.

## Deep dive

- [Components](./components/README.md) for implementation ownership.
- [Configuration](./configuration.md) for settings and persisted state.
- [Data model](./data-model.md) for image, settings, and log data.
- [Dependencies](./dependencies.md) for project and package dependencies.
- [Logging](./logging.md) for activity logging and diagnostics.
- [Security](./security.md) for trust boundaries and mitigations.
- [Integrations](./integrations.md) for external service boundaries.

## Flows

- [Startup and execution](./flows/startup-and-execution.md)
- [Image resolution and extraction](./flows/image-resolution-and-extraction.md)
- [Settings and persistence](./flows/settings-and-persistence.md)
- [Failure and retry](./flows/failure-and-retry.md)

## Reference and maintenance

- [Build and deployment](./build-and-deployment.md)
- [Concurrency and scheduling](./concurrency-and-scheduling.md)
- [Error handling](./error-handling.md)
- [Invariants](./invariants.md)
- [State and persistence](./state-and-persistence.md)
- [Testing](./testing.md)
- [Change guide](./change-guide.md)
- [Troubleshooting](./troubleshooting.md)
- [User operations](./behaviour/user-operations.md)
- [Ambiguities and open questions](./ambiguities-and-open-questions.md)
- [Documentation maintenance](./documentation-maintenance.md)

## Root documents

- [Architecture](../ARCHITECTURE.md)
- [Contributing](../CONTRIBUTING.md)
- [Privacy](../PRIVACY.md)
- [Roadmap](../ROADMAP.md)
- [Security](../SECURITY.md)
- [License](../LICENSE)

Last reviewed: 2026-12-10. Coverage: source, project files, and workflows (`.github/workflows`). No HTTP controller API is exposed by this repository.
