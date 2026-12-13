[![Donate](https://img.shields.io/badge/-%E2%99%A5%20Donate-%23ff69b4)](https://hmlendea.go.ro/funding)
[![Build Status](https://github.com/hmlendea/honeygain-collector-linux/actions/workflows/dotnet.yml/badge.svg)](https://github.com/hmlendea/honeygain-collector-linux/actions/workflows/dotnet.yml)
[![Security Scan](https://github.com/hmlendea/honeygain-collector-linux/actions/workflows/security.yml/badge.svg)](https://github.com/hmlendea/honeygain-collector-linux/actions/workflows/security.yml)
[![License](https://img.shields.io/github/license/hmlendea/honeygain-collector-linux)](https://github.com/hmlendea/honeygain-collector-linux/blob/master/LICENSE)

# HoneyGain Collector Linux

A Linux console application that downloads the latest `honeygain/honeygain` image from Docker Hub, stores it privately, extracts it, and runs the resulting program directly, without Docker, without a container runtime, and without the official desktop application.

## 📑 Table of Contents

- [Capabilities](#capabilities)
- [Usage](#usage)
- [Known Limitations](#known-limitations)
- [System Requirements](#system-requirements)
- [Installation](#installation)
  - [Manual Installation](#manual-installation)
- [Configuration](#configuration)
  - [Configuration Files](#configuration-files)
  - [Settings](#settings)
  - [Data Locations](#data-locations)
- [Privacy and Data](#privacy-and-data)
- [Development](#development)
  - [Requirements](#requirements)
  - [Setup](#setup)
  - [Build](#build)
  - [Run](#run)
  - [Test](#test)
  - [Continuous Integration](#continuous-integration)
  - [Release](#release)
- [GitHub Actions](#github-actions)
- [Project Structure](#project-structure)
  - [Projects and Packages](#projects-and-packages)
  - [Directories](#directories)
- [Architecture](#architecture)
- [Deployment](#deployment)
  - [Observability](#observability)
- [Documentation](#documentation)
- [Contributing](#contributing)
- [Code of Conduct](#code-of-conduct)
- [Security](#security)
- [Support](#support)
- [Project Engagement](#project-engagement)
- [License](#license)

## ✨ Capabilities

- **Latest image tracking** — the registry tag is resolved on every run, and the platform manifest digest is recorded in the log.
- **Architecture matching** — `arm`, `arm64`, and `x64` hosts select the matching `linux/arm`, `linux/arm64`, or `linux/amd64` manifest.
- **Bounded extraction** — HoneyGain.ImageRuntime limits extracted size and archive entries, and validates archive paths.
- **Shared runtime implementation** — registry access, extraction, persistence, runtime planning, process execution, logging, and retry orchestration are supplied by HoneyGain.ImageRuntime.
- **Configuration file** — the device name, orchestrator endpoint, account assignment key, retry interval, storage directory, and extraction bounds are edited in `appsettings.json` under `imageRuntimeSettings`.
- **Supervised execution** — the extracted program is started as a native Linux child process, its output is forwarded to the log, and it is restarted after a configurable interval.
- **Graceful shutdown** — `Ctrl+C` cancels the download, the extraction, the retry delay, and the observation of the child process.
- **Single stored image** — the shared runtime retains only the active image version.
- **Exit codes** — the process reports a configuration error, a runtime failure, and a clean shutdown through distinct exit codes.

## 🚀 Usage

```bash
./HoneyGain.Collector.Linux
```

The collector reads `appsettings.json` from its own directory, and stops cleanly with `Ctrl+C`.

## ⚠️ Known Limitations

- Only the Linux architectures supported by HoneyGain.ImageRuntime and the published image are supported: `arm`, `arm64`, and `amd64`.
- The extracted program is started directly, so the host must be capable of running the image binary natively, without emulation.
- One collector instance manages one device name.
- The collector downloads the complete image when the manifest digest changes.

## 🖥️ System Requirements

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| Operating system | Any Linux distribution with glibc | A current distribution release |
| Processor | 32-bit ARM, 64-bit ARM, or x64 | 64-bit ARM or x64 |
| Connectivity | HTTPS access to the Docker registry and the orchestrator | An unmetered connection |
| .NET SDK for building | 10.0 | 10.0 or newer |

## 📦 Installation

[![Obtain it from GitHub](https://raw.githubusercontent.com/hmlendea/readme-assets/master/badges/stores/github.png)](https://github.com/hmlendea/honeygain-collector-linux/releases)

### Manual Installation

1. Download the archive for the processor architecture of the host from the [latest release](https://github.com/hmlendea/honeygain-collector-linux/releases/latest). The release contains the `linux-arm`, `linux-arm64`, and `linux-x64` archives.
2. Extract the archive into a directory that the collector may write to.
3. Edit `appsettings.json` beside the executable, as described in [Configuration](#configuration).
4. Run the executable, or install it as a service as described in [Deployment](#deployment).

The repository does not publish a package-manager installation route, so no package-manager command applies.

## ⚙️ Configuration

The collector binds its configuration from `appsettings.json`, which is read from the directory that contains the executable. The defaults below apply to every key that the file does not contain, and the file is never rewritten by the collector.

### Configuration Files

| File | Scope | Purpose |
|------|-------|---------|
| `appsettings.json` | The collector directory | Account assignment, image selection, resource bounds, retry interval, and storage directory. |

### Settings

The subsequent settings are recognised:
| Section | Key | Type | Default | Required | Description |
|---------|-----|------|---------|----------|-------------|
| Account | `orchestrator.deviceName` | `string` | — | Yes | The device name that the orchestrator assigns to this host. |
| Account | `orchestrator.url` | `string` | — | Yes | The absolute HTTPS address of the HoneyGain Orchestrator. |
| Account | `orchestrator.apiKey` | `string` | — | Yes | The bearer key that authorises the account request. |
| Runtime | `imageRuntimeSettings.deviceName` | `string` | — | Yes | The device name passed to the extracted HoneyGain program. |
| Behaviour | `retryIntervalMinutes` | `int` | `10` | No | The interval between a failure or an exit and the next run. |
| Storage | `storageDirectory` | `string` | — | No | The directory that holds the images and the logs; empty stores them beside the executable. |
| Image | `registryHost` | `string` | `registry-1.docker.io` | No | The host that serves manifests and layers. |
| Image | `registryAuthenticationHost` | `string` | `auth.docker.io` | No | The host that issues the anonymous pull token. |
| Image | `registryServiceName` | `string` | `registry.docker.io` | No | The service name that the token request declares. |
| Image | `imageRepository` | `string` | `honeygain/honeygain` | No | The repository of the image. |
| Image | `imageTag` | `string` | `latest` | No | The tag that is resolved on every run. |
| Limits | `maximumExtractedBytes` | `long` | `4294967296` | No | The largest total size to which the layers may extract. |
| Limits | `maximumArchiveEntries` | `int` | `200000` | No | The largest number of entries that one layer may contain. |

### Data Locations

| Platform or Scope | Location | Contents |
|-------------------|----------|----------|
| Collector directory | `appsettings.json` | Account assignment and configuration. |
| `storageDirectory`, or the collector directory | `images/linux-<architecture>-<digest>/rootfs` | Extracted image versions. |
| `storageDirectory`, or the collector directory | `logs/honeygain-collector-linux.log` | Activity log and forwarded program output. |

## 🛡️ Privacy and Data

HoneyGain Collector Linux obtains the HoneyGain account that the orchestrator assigns to the configured device name, and it forwards the account traffic that the extracted image produces.

For the detailed description of how the application handles privacy and personal data, see the [Privacy Statement](./PRIVACY.md).

| Data | Purpose | Storage | Retention | Optional |
|------|---------|---------|-----------|----------|
| Device name, orchestrator URL, and API key | Account assignment | `appsettings.json` | Until the operator changes the file | No |
| Image digest and extracted files | Running the program | `images/` | Until a newer digest replaces the previous image | No |
| Activity log | Diagnostics | `logs/honeygain-collector-linux.log` | Rotated by the configured retention | No |

## 🛠️ Development

### Requirements

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Setup

```bash
git clone https://github.com/hmlendea/honeygain-collector-linux.git
cd honeygain-collector-linux
dotnet restore HoneyGain.Collector.Linux.slnx
```

### Build

```bash
dotnet build HoneyGain.Collector.Linux.slnx -c Release
```

### Run

```bash
dotnet run --project HoneyGain.Collector.Linux/HoneyGain.Collector.Linux.csproj
```

### Test

```bash
dotnet test HoneyGain.Collector.Linux.slnx -c Release
```

The solution includes `HoneyGain.Collector.Linux.UnitTests`, `HoneyGain.Collector.Linux.ArchitectureTests`, and `HoneyGain.Collector.Linux.IntegrationTests`. Unit tests cover package contracts, configuration defaults, value records, runtime-platform mapping, runtime plans, path resolution, loader discovery, and settings persistence. Architecture tests validate project metadata, source conventions, assembly boundaries, naming and accessibility contracts, null/error-handling forms, configuration-key safety, and security-sensitive constructs. Integration tests exercise configuration, storage, registry protocol handling, tar extraction limits and traversal protection, runtime-plan construction, process execution, orchestrator responses, image reuse, startup failure, and cancellation with deterministic local fakes.

### Continuous Integration

The `.NET` workflow restores and builds the solution on every push and pull request to `master`. Reproduce it locally with the build command above.

### Release

Releases are produced by the [GitHub Release workflow](https://github.com/hmlendea/honeygain-collector-linux/blob/master/.github/workflows/github-release.yml), which runs when a release is published. The workflow derives the version from the release tag, determines the .NET version from `HoneyGain.Collector.Linux/HoneyGain.Collector.Linuxollector.Linux.csproj`, retrieves the upstream release helper from `https://raw.githubusercontent.com/hmlendea/dotnet-release-scripts/refs/heads/master/dotnet/10.0.sh`, and attaches the resulting archives to the GitHub release. The helper publishes every Linux runtime identifier that it defines, namely `linux-arm`, `linux-arm64`, and `linux-x64`.

**Note:** The release helper is retrieved and executed remotely by the workflow. Please review any external scripts before relying on them in your environment!

## ⚙️ GitHub Actions

| Workflow | Purpose | What it does |
|----------|---------|--------------|
| [.NET](https://github.com/hmlendea/honeygain-collector-linux/blob/master/.github/workflows/dotnet.yml) | Continuous integration | Determines the .NET version, restores, builds, and smoke-tests the solution on every push and pull request to `master`. |
| [GitHub Release](https://github.com/hmlendea/honeygain-collector-linux/blob/master/.github/workflows/github-release.yml) | Release delivery | Builds the Linux release archives through the shared release helper and attaches them to a published release. |
| [Security](https://github.com/hmlendea/honeygain-collector-linux/blob/master/.github/workflows/security.yml) | Security scanning | Checks for vulnerable packages and runs CodeQL analysis on pushes, pull requests, and a weekly schedule. |

## 🗂️ Project Structure

The solution contains a thin Linux host and delegates image-runtime behaviour to HoneyGain.ImageRuntime.

### Projects and Packages

| Project | Type | Purpose |
|---------|------|---------|
| `HoneyGain.Collector.Linux` | Console application (`net10.0`) | Linux host: settings loading, composition, process launching, DNS discovery, and cancellation. |
| `HoneyGain.ImageRuntime` | NuGet package (`2.0.0`) | Shared registry, extraction, persistence, runtime, logging, and retry orchestration. |
| `HoneyGain.Orchestrator.Client` | NuGet package (`1.0.0`) | Typed account assignment client for the HoneyGain orchestrator. |

### Directories

| Directory | Purpose |
|-----------|---------|
| `HoneyGain.Collector.Linux/` | Linux composition root and entry point. |
| `docs/` | Architecture, behaviour, configuration, and maintenance documentation. |
| `.github/workflows/` | Continuous integration, security scanning, and release delivery. |

## 🏗️ Architecture

HoneyGain Collector Linux separates the platform-independent collector from the Linux host, so the registry, extraction, and launch planning can be tested without a running host process.

See the [Architecture Documentation](./ARCHITECTURE.md) for the system context, principal components, runtime processes, ownership boundaries, dependencies, constraints, and extension points.

## 🚢 Deployment

The collector is deployed as a self-contained directory that contains the executable, its managed dependencies, and `appsettings.json`. It writes its images and log beside the executable unless `storageDirectory` redirects them, so the chosen storage directory must remain writable by the service user.

A systemd unit that keeps the collector running is:

```ini
[Unit]
Description=HoneyGain Collector
After=network-online.target

[Service]
Type=simple
User=honeygain
WorkingDirectory=/opt/honeygain-collector
ExecStart=/opt/honeygain-collector/HoneyGain.Collector.Linux
Restart=on-failure

[Install]
WantedBy=multi-user.target
```

### Observability

The collector writes progress, registry activity, extraction status, program output, exit codes, and retries to the configured log file. Every record includes its operation and operation status. NuciLog also writes formatted records to standard output, while raw program output is forwarded separately. Credentials and keys are never written.

## 📚 Documentation

The documentation describes the repository structure, the runtime flows, configuration, persistence, testing, and maintenance guidance.

| Resource | Description |
|----------|-------------|
| [Documentation index](./docs/INDEX.md) | Master navigation for the repository documentation. |
| [Quick start](./docs/quick-start.md) | Operator setup and contributor prerequisites. |
| [Architecture](./docs/architecture.md) | Shared package, Linux host, composition, and ownership boundaries. |
| [Flows](./docs/flows/startup-and-execution.md) | Startup, image processing, persistence, and retry flows. |
| [Testing](./docs/testing.md) | Test projects, commands, and host-validation boundaries. |

## 🤝 Contributing

You are welcome to submit any suggestion, feedback, or modification to this project.

When doing so, please:
- Maintain cross-platform compatibility
- Submit focused pull requests that conform to the existing code style
- Maintain your branch synchronised with `master`
- Revise the documentation when functionality changes
- Properly test all modifications, including edge cases and error conditions
- Include tests for additional or modified functionality
- Raise a new [issue](https://github.com/hmlendea/honeygain-collector-linux/issues) for problems or suggestions

See the [Contributing Guidelines](./CONTRIBUTING.md) for details on how to report issues, suggest enhancements, and submit changes.

## 📜 Code of Conduct

See the [Code of Conduct](./CODE_OF_CONDUCT.md) for the standards of conduct expected in all project spaces.

## 🔒 Security

HoneyGain Collector Linux runs a downloaded publisher-controlled program with the account that the orchestrator assigns, so it bounds every download, verifies every archive entry against its runtime root, and never writes credentials to the log.

For information on reporting security vulnerabilities, see the [Security Policy](./SECURITY.md).

## 💬 Support

For support, please [open an issue](https://github.com/hmlendea/honeygain-collector-linux/issues).

## 💝 Project Engagement

Discovered a problem with HoneyGain Collector Linux or have a suggestion for it? [Open an issue](https://github.com/hmlendea/honeygain-collector-linux/issues)!

If you find this project useful, consider [funding it](https://hmlendea.go.ro/funding) or starring ⭐️ it on GitHub!

[![Donate](https://raw.githubusercontent.com/hmlendea/readme-assets/master/donate_generic.png)](https://hmlendea.go.ro/funding)

## 📄 License

This project is being distributed under the `GNU General Public License v3.0 or later`.
See [LICENSE](./LICENSE) for additional information.