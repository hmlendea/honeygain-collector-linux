# Architecture

This document complements the root [architecture document](../ARCHITECTURE.md) with implementation-oriented navigation.

## Boundary

`HoneyGain.Collector.Linux` is a thin Linux host. `HoneyGain.ImageRuntime` owns registry access, extraction, persistence, process execution, logging, account retrieval, and retry orchestration.

```text
Program and LinuxCollectorRuntime
        |
        v
HoneyGain.ImageRuntime
        |
        +-- Docker Registry
        +-- Gatherers orchestrator
        +-- Extracted HoneyGain process
```

## Composition

`LinuxCollectorRuntime` creates the HTTP client, package registry client, extractor, native executor, image runner, and background runner. The process owns the runtime until cancellation or an unrecoverable exception.

## Ownership

- `Program` owns settings loading, cancellation, and exit codes.
- `LinuxCollectorRuntime` owns package composition and Linux architecture mapping.
- `HoneyGain.ImageRuntime` owns image, account, process, persistence, and retry semantics.
