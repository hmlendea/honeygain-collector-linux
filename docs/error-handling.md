# Error handling

`OrchestratorSettings` and `ImageRuntimeSettings` validate their required values. Registry, orchestrator, extraction, and process failures are logged by the package runner and retried after `retryIntervalMinutes`. Missing or malformed configuration prevents startup. Cancellation returns a clean exit from the loop.
