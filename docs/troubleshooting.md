# Troubleshooting

| Symptom | Likely cause | Resolution |
|---|---|---|
| The process exits with code 2 | The device name, the orchestrator URL, or the API key is missing. | Complete the `collectorSettings` section of `appsettings.json` and restart. |
| The image is unsupported | The host architecture is not mapped to `arm`, `arm64`, or `amd64`. | Use a supported Linux host. |
| Extraction stops with a safety error | A layer exceeds the byte, entry, path, or compression limits. | Inspect the image and the configured limits; do not disable the bounds without review. |
| The process repeatedly restarts | The child process exits or fails during the 20-second startup window. | Inspect the log and verify the host can run the image binary. |
| The image binary cannot start | The host lacks a glibc-compatible dynamic loader. | Use a glibc-based distribution that matches the image. |
| The account request fails | The orchestrator URL, the API key, or the device name is wrong. | Verify the configuration with the orchestrator operator. |
| The release CI cannot build | The .NET SDK version is unavailable on the runner. | Use the project workflow and the required .NET prerequisites. |
