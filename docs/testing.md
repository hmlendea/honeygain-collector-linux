# Testing

## Test projects

- `HoneyGainCollector.Core.UnitTests` tests the settings, the registry addressing and parsing, the platform mapping, the launch plans, the loader resolution, the extraction bounds and entry shapes, and the local image inventory with isolated doubles.
- `HoneyGainCollector.Core.IntegrationTests` tests the file persistence, the registry HTTP exchanges, the NuciAPI orchestrator exchange, the layer extraction, the runtime execution, the logging, the retries, and the end-to-end core pipeline.
- `HoneyGainCollector.ArchitectureTests` checks the project boundaries, the naming, the formatting, the error handling, the logging, the serialisation, the security conventions, and the test-source rules with Roslyn and ArchUnit.NET.

## Commands

```bash
dotnet test HoneyGainCollector.Core.UnitTests/HoneyGainCollector.Core.UnitTests.csproj
dotnet test HoneyGainCollector.Core.IntegrationTests/HoneyGainCollector.Core.IntegrationTests.csproj
dotnet test HoneyGainCollector.ArchitectureTests/HoneyGainCollector.ArchitectureTests.csproj
dotnet test HoneyGainCollector.slnx -c Release
```

The signal handling, the native process behaviour, the DNS discovery, and the release archives require validation on a real Linux host.
