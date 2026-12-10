# Concurrency and scheduling

`Program.Main` creates one runtime and starts `BackgroundCollector.RunContinuouslyAsync`.

`BackgroundCollector` performs one image run, waits for the child process termination event, and delays for the configured retry interval before starting again. Both the delay and the core operations observe cancellation.

Registry downloads are asynchronous and stream each layer. Tar extraction runs through a task because `TarReader` is synchronous. Process output is raised from process callbacks and forwarded to the logger. Logging implementations must remain safe for concurrent output lines.
