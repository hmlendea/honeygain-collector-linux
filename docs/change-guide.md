# Change guide

## Core behaviour

Change `HoneyGainCollector.Core` first. Preserve the interface contracts, add focused unit coverage, and add integration coverage when the file, HTTP, process, or archive behaviour changes.

## Linux behaviour

Use `LinuxCollectorRuntime` as the composition root. Keep host types out of the core classes. Changes to the process launcher, the architecture mapping, or the name-server discovery require host validation.

## Registry or image format

Update the registry models, the address construction, the extraction, the runtime planning, and the tests together. Preserve the platform selection, the digest identity, and the archive bounds.

## Settings

When adding or renaming persisted keys, update `CollectorSettings`, the `JsonSettingsStore` copying and merging, the tests, the README configuration, and this documentation. Treat the JSON shape as user data.

## Logging

Add new operations or fields through the core logging types, avoid sensitive values, and verify the file output.

## Documentation

Update the affected flow, component, invariant, and root-document links. Run the full test suite and inspect the release archives when the host behaviour changes.
