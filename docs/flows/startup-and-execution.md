# Startup and execution

1. `Program.Main` binds `appsettings.json` and validates required credentials.
2. `LinuxCollectorRuntime` creates the package services and selects the host architecture.
3. `BackgroundImageRunner.RunContinuouslyAsync` retrieves the account, runs the image, observes the child process, and delays before retrying.
4. `Ctrl+C` or `SIGTERM` cancels the loop and the HTTP, extraction, delay, and process-observation operations.
