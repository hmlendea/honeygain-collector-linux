# HoneyGain Collector Linux Architecture

This document describes the current architecture of HoneyGain Collector Linux, a Linux console application that downloads the latest `honeygain/honeygain` image from Docker Hub, extracts it into a private runtime root, and runs the extracted program directly. It covers the platform-independent core, the Linux host, and the boundary between them.

## 📑 Table of Contents

- [Purpose](#purpose)
- [System Context](#system-context)
- [Architectural Style](#architectural-style)
- [Runtime Process](#runtime-process)
- [Components](#components)
- [Data Architecture](#data-architecture)
- [Interfaces and Integrations](#interfaces-and-integrations)
- [Cross-Cutting Concerns](#cross-cutting-concerns)
  - [Security and Privacy](#security-and-privacy)
  - [Error Handling](#error-handling)
  - [Observability](#observability)
  - [Configuration](#configuration)
  - [Concurrency and Resource Use](#concurrency-and-resource-use)
- [Dependency Direction and Rules](#dependency-direction-and-rules)
- [External Dependencies](#external-dependencies)
- [Deployment and Operations](#deployment-and-operations)
- [Compatibility Contracts](#compatibility-contracts)
- [Testing and Verification](#testing-and-verification)
- [Design Constraints](#design-constraints)
- [Extension Points](#extension-points)
  - [Runtime Executor](#runtime-executor)
  - [Configuration Provider](#configuration-provider)
- [Source Map](#source-map)
- [Related Documentation](#related-documentation)

## 🎯 Purpose

HoneyGain Collector Linux runs the official HoneyGain program on a Linux host without Docker, without a container runtime, and without the official desktop application. Its responsibility is to resolve the latest image, to store it privately, to extract it, to start it with the account arguments that the container image documents, and to keep it running with a configurable retry. The document records the boundaries that keep the platform-independent core testable and the Linux host thin.

## 🌐 System Context

The collector is one process on the host. It exchanges data with the Docker registry and the gatherers orchestrator over HTTPS, it starts the extracted program as a child process, and it binds its configuration from `appsettings.json` beside its executable. The image publisher is upstream of the registry and controls the image contents.

```mermaid
graph LR
    Operator[Host operator] -->|configures and runs| Collector[HoneyGain Collector Linux]
    Collector -->|anonymous pull token, manifest, layers| Registry[Docker registry]
    Collector -->|device account assignment| Orchestrator[Gatherers orchestrator]
    Collector -->|starts with account arguments| Program[Extracted honeygain program]
    Program -->|account traffic| HoneyGain[HoneyGain service]
    Collector -->|reads| Settings[(appsettings.json)]
    Collector -->|appends| Log[(logs/honeygain-collector-linux.log)]
    Collector -->|extracts| Images[(images runtime roots)]
    Publisher[Image publisher] -->|publishes| Registry
```

The principal external boundaries are:
- **Docker registry:** The collector requests an anonymous pull token, resolves the platform manifest, and downloads the layers. The registry is owned by the image distributor.
- **Gatherers orchestrator:** The collector requests the account credentials that are assigned to the configured device name, using a bearer API key. The orchestrator is owned by the project maintainer.
- **Extracted program:** The collector starts the program from the extracted file system and forwards its output. The program is owned by its publisher, not by this repository.
- **HoneyGain service:** The extracted program contacts HoneyGain with the account credentials. The collector forwards that traffic but does not inspect it.
- **Host operator:** The operator enters the configuration and controls the host storage.

## 🏗️ Architectural Style

The repository implements a layered style with a strict port and adapter boundary. A platform-independent core holds the registry client, the extractor, the launch planning, the runtime contracts, and the logging, and the Linux host supplies the platform-specific adapters: the process launcher, the name-server source, the composition root, and the cancellation handling. The style keeps the core testable on a development machine without a running host process.

```mermaid
graph TB
    subgraph Linux["HoneyGainCollector (net10.0)"]
        PR[Program]
        RT[LinuxCollectorRuntime]
        PL[SystemProcessLauncher]
        AR[HostArchitecture]
    end
    subgraph Core["HoneyGainCollector.Core (net10.0)"]
        IG[ImageCollector]
        BG[BackgroundCollector]
        RC[RegistryClient]
        EX[ImageExtractor]
        PB[RuntimePlanBuilder]
        PE[NativeRuntimeExecutor]
        LG[CollectorLog]
    end
    PR --> RT
    RT --> BG
    BG --> IG
    IG --> RC
    IG --> EX
    IG --> PB
    PE --> PL
    RT --> AR
    RT --> PE
```

The principal architecture boundaries are:
- **Core:** Holds the collector logic and depends only on the BCL. It must not reference the Linux host.
- **Host:** Holds the Linux adapters and depends on the core. It supplies the implementations of the core's interfaces at the composition root.
- **Composition root:** `LinuxCollectorRuntime` wires the core services with the Linux adapters, so no core type resolves a host dependency.

## 🔄 Runtime Process

The collector starts when the operator runs the executable, and it runs continuously until the operator stops it with `Ctrl+C`.

```mermaid
flowchart TD
    Start[Program.Main] --> Load[Load settings]
    Load --> Credentials{Credentials present?}
    Credentials -->|no| Stop[Exit with code 2]
    Credentials -->|yes| Runtime[Create LinuxCollectorRuntime]
    Runtime --> Loop[BackgroundCollector.RunContinuouslyAsync]
    Loop --> Gather[ImageCollector.RunAsync]
    Gather --> Done{Running or failed?}
    Done -->|failed| Delay[Wait for the retry interval]
    Done -->|running| Observe[Wait for the program to exit]
    Observe --> Delay
    Delay --> Loop
```

The principal runtime sequence is:
1. `Program.Main` binds `appsettings.json` beside the executable and refuses to start when the device name, the orchestrator URL, or the orchestrator API key is absent.
2. `LinuxCollectorRuntime` composes the core services, resolves the host architecture, and enters `BackgroundCollector.RunContinuouslyAsync`.
3. Each iteration requests the account from the orchestrator, resolves the latest digest, extracts it when it is new, starts it, waits for exit, and then waits for the configured retry interval before the next iteration.

## 🧩 Components

| Component | Responsibility | Principal Dependencies | Lifetime or Ownership |
|-----------|----------------|------------------------|-----------------------|
| `LinuxCollectorRuntime` | Composes the core services with the Linux adapters and exposes the continuous run | `ImageCollector`, `CollectorLog`, `CollectorPaths`, `HostArchitecture`, `NativeRuntimeExecutor` | Owned by the process for the duration of the run |
| `BackgroundCollector` | Requests the device account and repeats the run with the retry interval | `IImageCollector`, `IAccountSource`, `ICollectorLog` | Created per run |
| `ImageCollector` | Resolves, extracts, and starts one image | `IRegistryClient`, `IImageExtractor`, `IRuntimeExecutor`, `RuntimePlanBuilder`, `ICollectorPaths` | Created per run |
| `RegistryClient` | Speaks the Docker Registry HTTP API v2 | `HttpClient` | Created per run |
| `ImageExtractor` | Unpacks a layer into the runtime root with bounds | `System.Formats.Tar` | Created per run |
| `RuntimePlanBuilder` | Builds the account arguments and the native process request | `CollectorPaths` | Static |
| `NativeRuntimeExecutor` | Starts the extracted entry point as a native Linux process | `IProcessLauncher`, `ICollectorLog`, `INameServerSource` | Created per run |
| `NetworkInterfaceNameServerSource` | Reads the name servers of the active network | `NetworkInterface` | Created per run |
| `CollectorLog` | Appends the activity log to a bounded file | File system | Created per run |
| `SystemProcessLauncher` | Starts a child process with redirected output | `System.Diagnostics.Process` | Foreground |
| `HostArchitecture` | Maps the process architecture to a registry architecture | `RuntimeInformation` | Static |
| `Program` | Loads settings, handles cancellation, and maps exit codes | `IConfiguration`, `LinuxCollectorRuntime` | Entry point |

## 💾 Data Architecture

The collector owns three artefacts: the settings file, the extracted images, and the activity log. The settings are the only personal data, and the images are keyed by the platform manifest digest so that an unchanged digest is reused.

```mermaid
flowchart LR
    Registry[Docker registry] -->|manifest| Digest[Platform digest]
    Digest -->|names| Directory[images/linux-ARCH-DIGEST]
    Registry -->|layers| Extract[ImageExtractor]
    Extract -->|files| Root[images DIGEST rootfs]
    Settings[appsettings.json] -->|arguments| Launch[RuntimePlanBuilder]
    Root --> Launch
    Launch -->|child process| Program[Extracted program]
    Program -->|output| Log[logs/honeygain-collector-linux.log]
    Digest -->|recorded in| Pointer[images/current-image]
```

| Data or Store | Owner | Representation and Storage | Lifecycle or Consistency |
|---------------|-------|----------------------------|--------------------------|
| `CollectorSettings` | `Program` | The `collectorSettings` section of `appsettings.json` beside the executable | Bound at start-up; the operator owns the file |
| Extracted image | `HoneyGainCollector.Core/Storage` | Decompressed file tree under `images/linux-ARCH-DIGEST/rootfs` | Created once per digest and reused while the digest is unchanged |
| Current image pointer | `ImageCollector` | A text file that holds the active image directory | Overwritten after each successful start |
| Activity log | `CollectorLog` | An append-only `logs/honeygain-collector-linux.log`, rotated by NuciLog | Appended per line; a failed append is ignored |

## 🔌 Interfaces and Integrations

| Interface or Integration | Direction | Contract | Owner | Failure Semantics |
|--------------------------|-----------|----------|-------|-------------------|
| Docker Registry HTTP API v2 | Outbound | HTTPS: token request, manifest request with the tag and platform accept headers, blob stream per digest | `RegistryClient` | A non-success status raises an exception, which the run reports and the background loop retries |
| Gatherers orchestrator | Outbound | HTTPS: device lookup with a bearer API key and a client identifier | `IAccountSource`, implemented by `OrchestratorClient` | A missing or invalid account raises an exception, which the loop logs and retries after the interval |
| Extracted program | Outbound | A child process started with quoted account arguments and the documented environment variables | `NativeRuntimeExecutor` | A start-up failure is logged and retried after the interval |
| Settings file | Inbound | A camelCase JSON document inside `appsettings.json` | `IConfiguration` | A missing or malformed file prevents start-up |
| Activity log | Outbound | Line-oriented text | `ICollectorLog` | Write failures are ignored so that logging never interrupts a run |
| Image extraction | Inbound | A layer stream plus its declared size | `IImageExtractor` | A bound violation aborts the extraction and leaves the previous image intact |
| Name-server discovery | Inbound | `INameServerSource`: the address of every accessible resolver | `INameServerSource` | When no resolver is found, public resolvers are recorded |
| Directory layout | Inbound | `ICollectorPaths`: the image, log, and pointer locations | `ICollectorPaths` | A missing directory is created on demand |
| Local image inventory | Inbound | `ILocalImageInventory`: the listing, resolution, retention, and removal of stored images | `ILocalImageInventory` | A failed removal reports without interrupting the run |

## 🧵 Cross-Cutting Concerns

### Security and Privacy

The trust boundary runs between the host and the Docker registry, between the host and the orchestrator, and between the host and HoneyGain. The collector downloads over HTTPS only, bounds the manifest size, the extracted size, the entry count, and the compression ratio, canonicalises every archive entry against the runtime root, and rejects absolute `..` traversal. The orchestrator API key lives in the settings file beside the executable, and the retrieved credentials are passed to the program as arguments and environment variables; they are never written to the activity log. The extracted program runs with the privileges of the collector user, without any container isolation.

### Error Handling

Failures originate in the network, in the orchestrator, in the archive, in the process launch, and in the program itself. An orchestrator failure is logged and retried without starting the image. A network or orchestrator failure raises an exception that the background loop reports and retries after the interval, so a transient outage does not terminate the collector. An archive violation raises an exception that aborts the extraction, which leaves the previous image intact. A program that exits during the start-up window is reported with its exit code and retried; a program that exits later is restarted after the interval. A cancellation request ends the loop cleanly and returns a zero exit code, while an unhandled failure returns a non-zero exit code.

### Observability

The collector emits one signal: the activity log. `CollectorLog` writes each line through NuciLog to the configured file, which creates its parent directory and rotates retained files. Each record includes the collector operation and operation status. NuciLog writes formatted records to standard output, while raw program output is forwarded separately. The log records the resolved digest, the per-layer progress, the extracted size, the selected execution mode, and the output of the program. It never records the orchestrator API key.

### Configuration

| Configuration Area | Source | Responsibility | Supersede or Secret Policy |
|--------------------|--------|----------------|---------------------------|
| Account assignment | `appsettings.json` | The device name, the orchestrator URL, and the orchestrator API key that determine the assigned account | Entered by the operator; the API key is never logged |
| Registry endpoints | `appsettings.json` | The registry host, the authentication host, the service name, the repository, and the tag | Defaults are compiled in and can be overridden |
| Scheduling | `appsettings.json` | The retry interval | Entered by the operator |
| Storage location | `appsettings.json` | The directory that holds the images and the logs | Empty stores them beside the executable |
| Extraction bounds | `appsettings.json` | The largest extracted size and the largest entry count | Defaults are compiled in |

### Concurrency and Resource Use

One program runs at a time. `BackgroundCollector` runs a single continuous loop that requests the device account, starts one image, observes it, and delays before the next iteration. The process output arrives on pool threads and is serialised by the logger. The extractor runs on a pool thread because the tar reader is synchronous. The download stream is held open only for the duration of one layer. Cancellation is observed by the network requests, the extraction, the retry delay, and the process observation.

## 🧭 Dependency Direction and Rules

The core is the stable centre, and the host depends on it. Interfaces declare what the core needs, and the host supplies the implementations at the composition root.

```mermaid
graph LR
    Host[HoneyGainCollector] --> Core[HoneyGainCollector.Core]
    Host --> CoreInterfaces[Core interfaces]
    CoreInterfaces -.implemented by.-> Host
    Core --> BCL[.NET Base Class Library]
```

The principal dependency rules are:
- `HoneyGainCollector.Core` must not reference `HoneyGainCollector` or any host-specific API.
- `HoneyGainCollector` may reference `HoneyGainCollector.Core` and the BCL.
- A core service receives its host dependency only through a constructor interface, never by resolving a host type.
- HTTPS is used for every network boundary, and no secret value is written to the activity log.

## 📦 External Dependencies

| Dependency | Responsibility | Integration Boundary | Architectural Consequence |
|------------|----------------|----------------------|---------------------------|
| `NuciAPI.Client` | Sends typed orchestrator requests and receives typed responses | `OrchestratorClient` | Keeps API request metadata and bearer authentication consistent |
| `NuciWeb.HTTP` | Creates the configured `HttpClient` | `LinuxCollectorRuntime` | Supplies the shared HTTP client; the registry and orchestrator clients depend on the abstraction, not on the package |
| `NuciLog` | Provides the file logger and rotates its output | `LinuxCollectorRuntime`, integration tests | Centralises structured logging and file retention |
| `System.Formats.Tar` | Reads the layer archives | `ImageExtractor` | Avoids a third-party archive dependency |
| Docker Registry HTTP API v2 | Supplies the manifests and the layers | `RegistryClient` | The protocol is implemented directly because no container runtime exists on the host |

## 🚀 Deployment and Operations

The collector ships as a self-contained directory that the operator installs, and it runs as a foreground process or under a service manager such as systemd.

| Concern | Current Design | Architectural Consequence |
|---------|----------------|---------------------------|
| Process topology | One collector process plus the child process of the extracted program | The program is supervised by the collector, and the retry policy lives in the collector |
| Persistent state | The settings file, the image directory, and the activity log beside the executable | The base directory must be writable by the service user |
| Install artefacts | Self-contained archives built for `linux-arm`, `linux-arm64`, and `linux-x64` | No .NET runtime is required on the host |
| Start-up | On demand, or through an operator-provided service unit | The operator supplies supervision across reboots |
| Resources | A single background loop and a bounded download | A small footprint, because the child process runs natively without a container runtime |

## 🛡️ Compatibility Contracts

| Contract | Owner | Invariant | Verification | Change Policy |
|----------|-------|-----------|--------------|---------------|
| `appsettings.json` shape | `Program` | camelCase keys, with device name, orchestrator URL, orchestrator API key, retry interval, storage directory, and the registry keys | Binding and shipped-configuration tests | A rename requires a migration, because the shipped file is user data |
| Container invocation | `RuntimePlanBuilder` | The account arguments match the published image, namely `tou-accept`, e-mail, password, and device | Unit tests that assert the exact argument order | A change follows a change in the published image |
| Platform digest directory name | `CollectorPaths` | `linux-architecture-digest` | Unit tests | A change invalidates the stored images, which are then re-downloaded |
| Supported architectures | `RuntimePlatform` and `HostArchitecture` | `arm`, `arm64`, and `amd64` mappings | Unit tests and the release runtime identifiers | A change must follow the image and the release helper |

## ✅ Testing and Verification

`HoneyGainCollector.Core.UnitTests` verifies the platform-independent core: the settings round trip, the registry addressing, the manifest parsing, the extraction bounds and traversal rejection, the platform mapping, the launch plan, and the account arguments. `HoneyGainCollector.Core.IntegrationTests` verifies persistence, registry access over a deterministic handler, layer extraction, runtime planning and execution, logging, retries, and the complete pipeline. `HoneyGainCollector.ArchitectureTests` enforces the dependency direction, the source conventions, and the project configuration. The native process behaviour, signal handling, and DNS discovery are additionally verified on a real Linux host.

Execute the principal automated verification with:

```bash
dotnet test HoneyGainCollector.slnx -c Release
```

## ⚠️ Design Constraints

- **glibc runtime:** The extracted program depends on the C library of the image, so the Linux host must provide a compatible dynamic loader; the collector therefore runs the program natively rather than through any emulation layer.
- **No container runtime:** Docker and containerd are not required, so the registry protocol and the layer extraction are implemented directly.
- **Publisher coupling:** The entry point, the environment variables, and the architecture set are controlled by the publisher, so the launch arguments are isolated in one builder with unit tests.
- **Architecture parity:** Releases include `linux-arm`, `linux-arm64`, and `linux-x64`, matching both the image and the verified release helper.

## 🔧 Extension Points

### Runtime Executor

1. Implement `IRuntimeExecutor` for a new execution strategy.
2. Select the implementation in `LinuxCollectorRuntime`, which is the composition root.
3. Add unit tests that preserve the launch-plan contract.

A new executor must keep the launch plan contract: it receives a `RuntimeLaunchPlan` and returns an `IRuntimeExecution` that reports the output and the exit code.

### Configuration Provider

1. Add provider configuration to the `ConfigurationBuilder` in `Program.Main`.
2. Keep the `collectorSettings` section contract stable, because the operator owns the file.
3. Add or update the shipped `appsettings.json` so that every recognised key is documented.

## 🗺️ Source Map

| Area | Path |
|------|------|
| Collector core | `HoneyGainCollector.Core` |
| Linux host | `HoneyGainCollector` |
| Unit tests | `HoneyGainCollector.Core.UnitTests` |
| Integration tests | `HoneyGainCollector.Core.IntegrationTests` |
| Architecture tests | `HoneyGainCollector.ArchitectureTests` |
| Continuous integration | `.github/workflows` |

## 📚 Related Documentation

- [README.md](./README.md)
- [SECURITY.md](./SECURITY.md)
- [PRIVACY.md](./PRIVACY.md)
- [CONTRIBUTING.md](./CONTRIBUTING.md)
