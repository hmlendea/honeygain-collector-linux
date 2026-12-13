# Configuration

`appsettings.json` beside the executable is the configuration source. `Program.Main` binds `orchestrator` to `OrchestratorSettings`, `imageRuntimeSettings` to `ImageRuntimeSettings`, and `nuciLoggerSettings` to `NuciLoggerSettings`. Package defaults apply to omitted values.

| Key | Default | Required | Purpose |
|---|---:|:---:|---|
| `orchestrator.deviceName` | — | Yes | Orchestrator device name. |
| `orchestrator.url` | — | Yes | HTTPS orchestrator address. |
| `orchestrator.apiKey` | — | Yes | Account-assignment bearer key. |
| `retryIntervalMinutes` | `10` | No | Delay between retries. |
| `storageDirectory` | Empty | No | Image and log storage root. |
| `imageRepository` | `honeygain/honeygain` | No | Image repository. |
| `imageTag` | `latest` | No | Image tag. |
| `maximumExtractedBytes` | `4294967296` | No | Extraction byte limit. |
| `maximumArchiveEntries` | `200000` | No | Per-layer entry limit. |
