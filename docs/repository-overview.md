# Repository overview

## Purpose

The repository builds a self-contained Linux console application that runs the HoneyGain image without Docker. It contains a platform-independent collector core, a Linux host, and three automated test projects.

## Entry points

- `HoneyGainCollector/Program.cs` loads the settings, coerces cancellation, and maps exit codes.
- `HoneyGainCollector/LinuxCollectorRuntime.cs` composes the core services with the Linux adapters.
- `HoneyGainCollector/SystemProcessLauncher.cs` starts a child process with redirected output.
- `HoneyGainCollector/HostArchitecture.cs` maps the process architecture to a registry architecture.
- `HoneyGainCollector.Core/Service/ImageCollector.cs` performs one image resolve, extract, and start operation.

## Scope

The application owns registry access, account retrieval, archive extraction, local image retention, process supervision, and settings loading. The extracted HoneyGain program and the HoneyGain service remain external dependencies.

## Project map

| Project | Target | Responsibility |
|---|---|---|
| `HoneyGainCollector.Core` | `net10.0` | Platform-independent collector logic. |
| `HoneyGainCollector` | `net10.0` | Linux entry point, composition root, process launcher, and DNS discovery. |
| `HoneyGainCollector.Core.UnitTests` | `net10.0` | Isolated core tests. |
| `HoneyGainCollector.Core.IntegrationTests` | `net10.0` | File, HTTP, extraction, runtime, and pipeline integration tests. |
| `HoneyGainCollector.ArchitectureTests` | `net10.0` | Roslyn and ArchUnit.NET repository fitness tests. |
