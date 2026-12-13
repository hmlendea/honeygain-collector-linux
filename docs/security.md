# Security model

The host receives untrusted manifests and layers from the registry, account credentials from the orchestrator, and starts the publisher-controlled extracted program with the collector user's privileges.

The `HoneyGain.ImageRuntime` package provides HTTPS registry access, bounded extraction, archive-path validation, and credential-safe logging. `HoneyGain.Orchestrator.Client` provides HTTPS account access. The settings file contains the orchestrator API key and should be permission-restricted. No container isolation is provided.
