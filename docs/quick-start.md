# Quick start

## Run the collector

1. Download the archive for the processor architecture of the host from the latest GitHub release.
2. Extract the archive into a directory that the operator may write to.
3. Edit `appsettings.json` beside the executable and set `deviceName`, `orchestratorUrl`, and `orchestratorApiKey` under the `imageRuntimeSettings` section.
4. Run the executable. Stop it with `Ctrl+C`.

The orchestrator supplies the HoneyGain credentials for each run, so the account password is not stored in `appsettings.json`.

## Build locally

Install the .NET 10 SDK, then run:

```bash
dotnet restore HoneyGain.Collector.Linux.slnx
dotnet build HoneyGain.Collector.Linux.slnx -c Release
dotnet test HoneyGain.Collector.Linux.slnx -c Release
```

See [build and deployment](./build-and-deployment.md) and [testing](./testing.md) for the separate commands and CI behaviour.
