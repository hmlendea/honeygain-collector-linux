# Invariants

- The core project does not reference host APIs.
- Only one continuous collector run is active per process.
- The active image is selected by the `current-image` pointer when it resolves.
- A new image is extracted into its own digest-labelled directory before older images are removed.
- Archive destinations must remain inside the image runtime root.
- Extraction observes the maximum total bytes, the maximum entries per layer, and a maximum compression ratio.
- The expected entry point is `app/honeygain` under the extracted root.
- The process receives the account values in the documented argument order and environment variable names.
- Cancellation stops waiting, retries, and process observation without treating cancellation as an error.
- Configuration is bound from `appsettings.json` with case-insensitive camelCase keys, and missing keys apply their defaults.
- Downloaded images and logs are written below `storageDirectory` when it is set, and below the executable directory otherwise.
- Logging failure does not interrupt the collector.
- The orchestrator API key and the account password must not be persisted in logs.
