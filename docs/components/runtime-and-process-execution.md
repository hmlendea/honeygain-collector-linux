# Runtime and process execution

`HoneyGain.ImageRuntime.Runtime` owns launch-plan construction and native execution. `HoneyGain.ImageRuntime.Processes` owns process launching and output forwarding. The host selects `NativeRuntimeExecutor` at the composition root.
