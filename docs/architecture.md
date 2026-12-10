# Architecture

This document complements the root [architecture document](../ARCHITECTURE.md) with implementation-oriented navigation.

## Boundary

`HoneyGainCollector.Core` depends on the base class library and declares interfaces for settings, registry access, extraction, process launching, runtime execution, and logging. `HoneyGainCollector` supplies the Linux implementations and composes the graph in `HoneyGainCollector.LinuxCollectorRuntime`.

```text
Program and LinuxCollectorRuntime
        |
        v
BackgroundCollector -> ImageCollector -> RegistryClient
                         |              |
                         v              v
                   ImageExtractor   Docker Registry
                         |
                         v
                   NativeRuntimeExecutor -> SystemProcessLauncher
```

## Composition

`LinuxCollectorRuntime` creates the HTTP client, `RegistryClient`, `ImageExtractor`, `NativeRuntimeExecutor`, `ImageCollector`, and `BackgroundCollector`. The process owns the runtime until cancellation or an unrecoverable exception.

## Ownership

- `Program` owns settings loading, cancellation, and exit codes.
- The core owns image, account, and process semantics, but not host APIs.
- `BackgroundCollector` serialises the continuous loop within one process.

## Extension points

Implement `ISettingsStore`, `IRegistryClient`, `IImageExtractor`, `IRuntimeExecutor`, `IProcessLauncher`, or `INameServerSource` at a composition boundary. Preserve the contracts in [invariants](./invariants.md) and add unit or integration coverage before changing the host.
