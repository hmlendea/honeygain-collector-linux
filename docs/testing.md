# Testing

The repository contains one executable project and no bespoke test projects. The shared `HoneyGain.ImageRuntime` package supplies its own implementation and package-level verification.

## Commands

```bash
dotnet build HoneyGain.Collector.Linux.slnx -c Release
dotnet run --project HoneyGain.Collector.Linux/HoneyGain.Collector.Linux.csproj -- --help
```

The native process, signal handling, network access, and release archives require validation on a Linux host.
