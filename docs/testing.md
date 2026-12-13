# Testing

The repository contains one executable project, dedicated unit, architecture, and integration test projects. The shared `HoneyGain.ImageRuntime` package supplies its own implementation and package-level verification. Unit tests cover deterministic package contracts, configuration defaults, value records, runtime-platform mapping, runtime plans, path resolution, and settings persistence. Architecture tests enforce project metadata, source-file conventions, assembly boundaries, namespace placement, and documented production contracts. Integration tests exercise the host/package boundary with deterministic local HTTP handlers, temporary storage, synthetic tar layers, fake runtime services, and a real local child process; external registry, orchestrator, and HoneyGain traffic are never required.

## Commands

```bash
dotnet build HoneyGain.Collector.Linux.slnx -c Release
dotnet test HoneyGain.Collector.Linux.slnx -c Release
dotnet run --project HoneyGain.Collector.Linux/HoneyGain.Collector.Linux.csproj -- --help
```

The unit and integration projects cover deterministic configuration, registry, orchestrator, extraction, storage, runtime-plan, process, and cancellation scenarios without external network access. The native process, signal handling, live network access, and release archives still require validation on a Linux host.
