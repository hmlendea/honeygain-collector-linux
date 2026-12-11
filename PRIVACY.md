# Privacy and Personal Data

This document describes how HoneyGain Collector Linux handles personal data while it runs the published HoneyGain program on a Linux host. It covers the collector application and the verified integrations that its configuration enables.

## 📑 Table of Contents

- [What This Document Covers](#what-this-document-covers)
- [Self-Hosted Deployments](#self-hosted-deployments)
- [Data We Handle](#data-we-handle)
  - [Data Provided to the Application](#data-provided-to-the-application)
  - [Data Generated or Collected by the Application](#data-generated-or-collected-by-the-application)
  - [Data Received from Integrations](#data-received-from-integrations)
- [Processing and Use](#processing-and-use)
- [Storage, Retention, and Deletion](#storage-retention-and-deletion)
- [External Processing and Integrations](#external-processing-and-integrations)
- [User Controls and Requests](#user-controls-and-requests)
- [International Transfers](#international-transfers)
- [Data Protection and Security](#data-protection-and-security)
- [Document Changes](#document-changes)
- [Contact](#contact)

## 🔎 What This Document Covers

This document describes how HoneyGain Collector Linux at https://github.com/hmlendea/honeygain-collector-linux manages personal data. It covers the application conduct and verified integrations described below. Where the software is self-hosted, the instance operator may have separate responsibilities described below.

## 🏠 Self-Hosted Deployments

Every deployment of HoneyGain Collector Linux is self-hosted. The project maintainers do not operate a collector instance on behalf of users, and the application does not send any data to the maintainers. The host operator controls the instance's configuration, local storage, logs, backups, access controls, preservation, and request handling, because the project does not control any of those functions.

The application sends data only to the services that its configuration names: the Docker registry that serves the image, and the HoneyGain gatherers orchestrator that assigns the account credentials to the configured device. It has no telemetry, no crash reporting, no update check, and no analytics that report to the maintainers, and no such process exists to deactivate.

## 📥 Data We Handle

### Data Provided to the Application

- The device name, the orchestrator URL, and the orchestrator API key, which the operator writes into `appsettings.json` beside the executable.
- The retry interval and the registry overrides, which tune the behaviour of the collector.

### Data Generated or Collected by the Application

- The resolved image digest and the extracted image files.
- A local activity log that records the resolution steps, the download steps, the extracted size, the exit codes, and the output that the extracted program prints. The log never records the account password or the orchestrator API key.

### Data Received from Integrations

- The HoneyGain account credentials that the orchestrator returns for the configured device name, which the collector passes to the extracted program.
- Image manifests and image layers from the Docker registry, which are not personal data.
- Whatever the extracted program receives from HoneyGain while it runs, which the collector forwards but does not inspect or persist beyond the activity log.

## 🧭 Processing and Use

The application processes the data described above for these verified functions:
- Account assignment — the device name, the orchestrator URL, and the orchestrator API key
- Image resolution and extraction — the image digest and the image layers
- Account registration by the extracted program — the e-mail address, the password, and the device name
- Diagnostics for the operator — the activity log lines
- Scheduling of retries — the retry interval

## 🗄️ Storage, Retention, and Deletion

The operator writes `appsettings.json` beside the executable, and it holds the orchestrator API key and the device name. The downloaded images and their extracted files are stored under `images/linux-<architecture>-<digest>/rootfs`, and the activity log is stored in `logs/honeygain-collector-linux.log`. Both reside below the configured `storageDirectory` when it is set, and beside the executable otherwise. The collector replaces a superseded image version when a new digest is extracted. These files persist until the operator changes or removes them, and the operator controls deletion because the files reside in the directory that the operator chose.

## 🔗 External Processing and Integrations

The application has built-in transfers to the services below. It has no other external transfer.

| Service or integration | Purpose | Data involved | Configuration or documentation |
|-----------------------|---------|---------------|--------------------------------|
| Docker registry (`registry-1.docker.io`, `auth.docker.io`) | Resolving and downloading the image | The public address of the host, as for any download | Configured in `appsettings.json` |
| HoneyGain gatherers orchestrator | Assigning account credentials to the device | The device name and the orchestrator API key | Configured in `appsettings.json` |
| HoneyGain, through the extracted program | Operating the HoneyGain account | The account credentials that the orchestrator assigned, and the traffic that the program produces | Configured by the operator |

## ⚙️ User Controls and Requests

The following documented controls or request procedures are available:
- Change or remove the stored configuration — edit or delete `appsettings.json`
- Remove the downloaded images and the activity log — delete the `images/` and `logs/` directories beside the executable
- Prevent network transfers — stop the collector process and remove the configured orchestrator and registry endpoints

## 🌍 International Transfers

The operator chooses the host on which the collector runs, so the operator controls the deployment location. The Docker registry and the HoneyGain service operate internationally, so the registry request and the account traffic are transferred to the locations from which those services respond.

## 🛡️ Data Protection and Security

The orchestrator API key is stored in `appsettings.json`, which the operator must protect with appropriate file permissions. The account credentials are passed to the extracted program as process arguments and environment variables, and they are never written to the activity log. The operator is responsible for updating the host, for restricting access to the deployment directory, for protecting the service account, and for removing the stored files before decommissioning the host. No absolute security is promised.

The original maintainers are not responsible for changes, modifications, or privacy issues introduced by downstream forks.

## 🔄 Document Changes

Update this document when application data processes, storage, integrations, or deployment responsibilities change. The current version is published at [PRIVACY.md](./PRIVACY.md).

## 📬 Contact

For questions about application data handling, contact the project maintainers. For a self-hosted instance, contact the instance operator, unless the project explicitly manages the request. Include the application version and the host distribution; do not send passwords, access tokens, or other secrets.
