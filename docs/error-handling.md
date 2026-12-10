# Error handling

## Configuration

The configuration is bound from `appsettings.json` at start-up; a missing file or malformed JSON prevents the process from starting. Invalid values are rejected by `CollectorSettings.Validate`. The process does not start the loop when the required device name, orchestrator URL, or API key is absent, and it returns exit code `2`.

## Network

A non-success registry or orchestrator response raises from `HttpClient`. Missing tokens, invalid manifests, missing layers, invalid account responses, and unsupported architectures raise explicit `InvalidOperationException` or `PlatformNotSupportedException` failures. An orchestrator response whose body is not a NuciAPI document is reported as an invalid account response, so the JSON parser error does not cross the service boundary. The background loop logs the failure and retries after `retryIntervalMinutes`.

## Extraction

Archive traversal, excessive entry counts, excessive extracted bytes, and excessive compression ratios abort the current extraction. The digest-specific directory prevents an incomplete new image from replacing the previous image.

## Process execution

A missing entry point prevents launch. A process that exits during the startup window is reported as a failed start. A process that exits after startup is disposed and restarted after the retry interval. Cancellation terminates the wait and exits the loop with exit code `0`.

## Logging and cleanup

File-system failures while writing logs or removing old images are tolerated or reported without taking down the main run.
