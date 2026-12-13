# Logging

`LinuxCollectorRuntime` configures `ImageRuntimeLog` through `NuciLoggerSettings`, enables file output, resolves relative paths inside `logs/`, and tolerates write failures. The runtime package records image resolution, download, execution, retention, retries, and process output; `HoneyGain.Orchestrator.Client` records account retrieval without writing credentials.
