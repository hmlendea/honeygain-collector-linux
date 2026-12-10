# Startup and execution

1. `Program.Main` loads `collector-settings.json` and validates the required configuration.
2. `LinuxCollectorRuntime` composes the HTTP client, the registry client, the extractor, the native executor, the image collector, and the background collector.
3. `BackgroundCollector.RunContinuouslyAsync` requests the account, runs one image, observes the child process, and delays before the next iteration.
4. `Ctrl+C` cancels the loop, the network requests, the extraction, the delay, and the process observation.
