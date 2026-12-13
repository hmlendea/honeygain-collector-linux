# Failure and retry

Network, account, manifest, extraction, and launch failures are recorded by `BackgroundImageRunner`, which waits for `retryIntervalMinutes` before another iteration. A child process that exits is restarted after the same interval. Cancellation ends the loop without an error.
