# Configuration

`appsettings.json` beside the executable is the configuration source. `Program.Main` binds `imageRuntimeSettings` to `ImageRuntimeSettings` and `nuciLoggerSettings` to `NuciLoggerSettings`. Package defaults apply to omitted values.

| Key | Default | Required | Purpose |
|---|---:|:---:|---|
| `deviceName` | — | Yes | Orchestrator device name. |
| `orchestratorUrl` | — | Yes | HTTPS orchestrator address. |
| `orchestratorApiKey` | — | Yes | Account-assignment bearer key. |
| `retryIntervalMinutes` | `10` | No | Delay between retries. |
| `storageDirectory` | Empty | No | Image and log storage root. |
| `imageRepository` | `honeygain/honeygain` | No | Image repository. |
| `imageTag` | `latest` | No | Image tag. |
| `maximumExtractedBytes` | `4294967296` | No | Extraction byte limit. |
| `maximumArchiveEntries` | `200000` | No | Per-layer entry limit. |
