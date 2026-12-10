# Failure and retry

A network, orchestrator, manifest, extraction, or launch failure terminates the current iteration. `BackgroundCollector` records the failure, waits for the configured retry interval, and runs again. A child process that exits during the start-up window is reported with its exit code and retried; a child process that exits later is restarted after the interval. Cancellation ends the loop without an error.
