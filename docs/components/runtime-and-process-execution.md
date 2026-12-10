# Runtime and process execution

`HoneyGainCollector.Core/Runtime` owns the launch plan, the plan builder, the runtime executor contracts, and `NativeRuntimeExecutor`, which starts the extracted entry point as a native Linux process. `HoneyGainCollector.Core/Processes` owns the process launcher abstraction and the diagnostics-process wrapper.
