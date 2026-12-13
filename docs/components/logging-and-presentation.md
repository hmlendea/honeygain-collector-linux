# Logging and diagnostics

`HoneyGain.ImageRuntime.Logging.ImageRuntimeLog` writes structured runtime records through NuciLog. `LinuxCollectorRuntime` configures the file destination and tolerates logging write failures. Credentials are not written to logs.
