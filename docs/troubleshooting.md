# Troubleshooting

| Symptom | Likely cause | Resolution |
|---|---|---|
| Exit code 2 | Required account settings are absent. | Complete `imageRuntimeSettings` in `appsettings.json`. |
| Unsupported image | Host architecture has no matching image manifest. | Use a supported Linux architecture. |
| Repeated restarts | The child process exits or fails during startup. | Inspect the log and verify native image compatibility. |
| Account request failure | Orchestrator URL, API key, or device name is invalid. | Verify the configuration with the orchestrator operator. |
