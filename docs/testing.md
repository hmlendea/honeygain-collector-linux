# Testing

The repository contains one executable project and a dedicated architecture-test project. The shared `HoneyGain.ImageRuntime` package supplies its own implementation and package-level verification. Architecture tests enforce project metadata, source-file conventions, assembly boundaries, namespace placement, and documented production contracts; runtime behaviour and package internals remain package-owned.

## Commands

```bash
dotnet build HoneyGain.Collector.Linux.slnx -c Release
dotnet test HoneyGain.Collector.Linux.slnx -c Debug
dotnet run --project HoneyGain.Collector.Linux/HoneyGain.Collector.Linux.csproj -- --help
```

The native process, signal handling, network access, and release archives require validation on a Linux host.
