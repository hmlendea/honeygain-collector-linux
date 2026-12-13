# Logging

`LinuxCollectorRuntime` configures `ImageRuntimeLog` through `NuciLoggerSettings`, enables file output, resolves relative paths inside `logs/`, and tolerates write failures. The package records account retrieval, image resolution, download, execution, retention, retries, and process output without writing credentials.
