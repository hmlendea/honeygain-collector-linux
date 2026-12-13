# Data model

## Settings

`OrchestratorSettings` holds the persisted endpoint and API key. `ImageRuntimeSettings` holds the image configuration and runtime account credentials. `Program` binds both sections of `appsettings.json`; the runtime-only `emailAddress` and `password` values are excluded from serialisation.

## Image state

An image is identified by a filesystem label such as `linux-arm64-<digest-without-prefix>`. Its runtime root is the `rootfs` child directory. `current-image` records the active image directory. `LocalImageInventory` reports the label, the derived digest, the completeness, the active status, and the byte size.

The effective image selection prefers the pointer target, then the newest complete image, then the newest image of any completeness.

## Logs

`NuciLog` writes line-oriented records to the configured log path, creates its parent directory, and retains rotated files. Every record contains an operation and operation status. `NuciLog` writes the formatted record to standard output; `ImageRuntimeLog` records runtime output through NuciLog.

## Runtime contract

`RuntimeLaunchPlan` carries the extracted runtime root, the ordered executable arguments, and the environment variables. `RuntimePlanBuilder` applies the account values to both the command line and to `EMAIL`, `PASSWORD`, and `DEVICE_NAME`, and then builds the `ProcessLaunchRequest` that sets the entry point, the working directory, and `LD_LIBRARY_PATH`.
