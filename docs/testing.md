# Testing

The repository contains one executable project, a dedicated architecture-test project, and a dedicated integration-test project. The shared `HoneyGain.ImageRuntime` package supplies its own implementation and package-level verification. Architecture tests enforce project metadata, source-file conventions, assembly boundaries, namespace placement, and documented production contracts. Integration tests exercise the host/package boundary with deterministic local HTTP handlers, temporary storage, synthetic tar layers, fake runtime services, and a real local child process; external registry, orchestrator, and HoneyGain traffic are never required.

## Commands

```bash
dotnet build HoneyGain.Collector.Linux.slnx -c Release
dotnet test HoneyGain.Collector.Linux.slnx -c Release
dotnet run --project HoneyGain.Collector.Linux/HoneyGain.Collector.Linux.csproj -- --help
```

The integration project covers deterministic registry, orchestrator, extraction, storage, runtime-plan, process, and cancellation scenarios without network access. The native process, signal handling, live network access, and release archives still require validation on a Linux host.
