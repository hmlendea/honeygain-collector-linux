# Testing

The repository contains one executable project and no bespoke test projects. The shared `HoneyGain.ImageRuntime` package supplies its own implementation and package-level verification.

## Commands

```bash
dotnet build HoneyGainCollector.slnx -c Release
dotnet run --project HoneyGainCollector/HoneyGainCollector.csproj -- --help
```

The native process, signal handling, network access, and release archives require validation on a Linux host.
