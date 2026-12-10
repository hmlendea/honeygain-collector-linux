# HoneyGain Collector Linux Roadmap

This roadmap covers the planned evolution of HoneyGain Collector Linux over the next two quarters. The project is maintained during spare time, so priorities are indicative rather than committed, and uncertain labour is marked as tentative.

## 📑 Table of Contents

- [Current Focus](#current-focus)
- [Planned Labour](#planned-labour)
  - [Near-Term Horizon](#near-term-horizon)
  - [Mid-Term Horizon](#mid-term-horizon)
  - [No Fixed Horizon](#no-fixed-horizon)
  - [Long-Term Horizon](#long-term-horizon)
- [Objectives](#objectives)
- [Dependencies and Risks](#dependencies-and-risks)
- [Out of Scope](#out-of-scope)
- [Contribution](#contribution)
- [Support](#support)

## 🎯 Current Focus

- **In Progress**: Reliable native execution — the extracted entry point runs with the same account arguments as the published container, directly on the host (Next 30 days)
- **Planned**: Service-manager documentation — ship a tested systemd unit beside the release (Q1 2027)
- **Tentative**: Resumable layer downloads — keep partially downloaded layers so an interrupted run does not restart the whole download (No fixed period)

## 🗺️ Planned Labour

### Near-Term Horizon

- Report the extracted size, the free space, and the selected execution mode in the log.
- Check the tag digest in the background and log when a new image appears without a manual run.
- Persist and report the last successful run time.

### Mid-Term Horizon

- Share unchanged layers between image digests, because consecutive images usually repeat their base layers.
- Remove image versions that have not been used for a configurable period.
- Allow the retry interval to be overridden per command-line option.

### No Fixed Horizon

- Add an export and import of the settings so that a host can be moved without retyping the configuration.
- Report the account balance that the extracted image prints.

### Long-Term Horizon

- Support additional HoneyGain-compatible images from the same interface.
- Provide an optional companion service that records the traffic history across hosts.

## 🧱 Objectives

| Objective | Target Period | Result | Status |
|-----------|---------------|---------|--------|
| Reliable native execution | Q4 2026 | The extracted entry point runs with the documented account arguments as a native Linux process | In Progress |
| Release parity | Q4 2026 | Releases contain the `linux-arm`, `linux-arm64`, and `linux-x64` archives | In Progress |
| Layer reuse | Q1 2027 | A new digest downloads only the layers that changed | Planned |
| Storage hygiene | Q1 2027 | Unused image versions are removed automatically | Planned |

## ⚠️ Dependencies and Risks

- The image is a glibc program, so the host must provide a compatible dynamic loader — an incompatible distribution prevents start-up — the release documentation states the requirement, and the startup window reports an immediate failure.
- The publisher controls the entry point, the environment variables, and the architecture set — a change there can break the launch arguments — the arguments are isolated in one builder with unit tests.
- Downloading several hundred megabytes is expensive — a run can consume the host bandwidth allowance — the collector reuses extracted images by digest and downloads only when the digest changes.
- The HoneyGain account rejects a device name that is already active elsewhere — a run fails with a clear message — the device name is mandatory and explained in the documentation.
- The release helper is retrieved and executed remotely by the workflow — an upstream change can alter the published artefacts — the helper is pinned to a versioned path and the artefacts are verified after a release.

## 🚫 Out of Scope

- Running Docker, containerd, or any other container runtime on the host.
- Bundling the HoneyGain image or its binaries with the application.
- Managing or purchasing HoneyGain accounts.
- Emulating a foreign processor architecture.
- Circumventing the terms of service of HoneyGain.

## 🤝 Contribution

External contributions are welcome. Propose roadmap refinements or implementation suggestions via repository [issues](https://github.com/hmlendea/honeygain-collector-linux/issues) and focused pull requests aligned with current priorities.

## 💬 Support

For roadmap questions, proposals, or clarifications, [open an issue](https://github.com/hmlendea/honeygain-collector-linux/issues).
