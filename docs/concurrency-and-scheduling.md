# Concurrency and scheduling

`Program.Main` creates one runtime and starts `BackgroundImageRunner`. The package performs one image run at a time, observes the child process, and waits for the configured retry interval. Cancellation is propagated to network requests, extraction, delays, and process observation.
