# Change guide

## Shared runtime behaviour

Change `HoneyGain.ImageRuntime` first. Preserve the interface contracts, add focused unit coverage, and add integration coverage when the file, HTTP, process, or archive behaviour changes.

## Linux behaviour

Use `LinuxCollectorRuntime` as the composition root. Keep host types out of host classes. Changes to the process launcher, the architecture mapping, or the name-server discovery require host validation.

## Registry or image format

Update the registry models, the address construction, the extraction, the runtime planning, and the tests together. Preserve the platform selection, the digest identity, and the archive bounds.

## Settings

When adding or renaming a configuration key, update `ImageRuntimeSettings`, the shipped `appsettings.json`, the README configuration, and this documentation. Treat the shipped `appsettings.json` as user data.

## Logging

Add new operations or fields through the package logging APIs, avoid sensitive values, and verify the file output.

## Documentation

Update the affected flow, component, invariant, and root-document links. Run the full test suite and inspect the release archives when the host behaviour changes.
