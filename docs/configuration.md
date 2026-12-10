# Configuration

## Settings file

`collector-settings.json` beside the executable is the single configuration source. `JsonSettingsStore` reads it with case-insensitive camelCase keys and merges it over the compiled defaults, so an absent or partial file still yields a valid configuration. `collector-settings.example.json` in the repository root documents every recognised key.

| Key | Default | Required | Purpose |
|---|---|---|---|
| `deviceName` | — | Yes | The device that the orchestrator uses to assign an account. |
| `orchestratorUrl` | — | Yes | The absolute HTTPS address of the gatherers orchestrator. |
| `orchestratorApiKey` | — | Yes | The bearer key for the account request. |
| `retryIntervalMinutes` | `10` | No | The interval between a failure or exit and the next run. |
| `registryHost` | `registry-1.docker.io` | No | The registry manifest and blob host. |
| `registryAuthenticationHost` | `auth.docker.io` | No | The anonymous pull-token host. |
| `registryServiceName` | `registry.docker.io` | No | The service name the token request declares. |
| `imageRepository` | `honeygain/honeygain` | No | The repository of the image. |
| `imageTag` | `latest` | No | The tag resolved on every run. |
| `maximumExtractedBytes` | `4294967296` | No | The largest total size the layers may extract to. |
| `maximumArchiveEntries` | `200000` | No | The largest number of entries a layer may contain. |

## Validation

`CollectorSettings.Validate` rejects a blank device name, a non-HTTPS or non-absolute orchestrator URL, a blank registry host, repository, or tag, and non-positive bounds. `Program.Main` refuses to start when the credentials are incomplete.

## Secret handling

The orchestrator API key is the only secret in the settings file. The retrieved account password is held only in memory for the duration of a run, and neither value is written to the activity log.
