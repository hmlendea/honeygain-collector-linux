# Invariants

- The host owns composition; image-runtime semantics remain in `HoneyGain.ImageRuntime`.
- One continuous image run is active per process.
- Image directories are keyed by platform and manifest digest.
- Archive extraction remains bounded and confined to the runtime root.
- The image entry point is `app/honeygain`.
- Credentials and API keys are not written to logs.
- Cancellation ends the loop without being treated as a failure.
