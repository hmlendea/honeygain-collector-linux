# Logging

## Framework and destination

`LinuxCollectorRuntime` configures `NuciLogger` with the settings bound from `nuciLoggerSettings`, enables file output, tolerates write failures, creates the log directory before logger construction, and resolves relative log paths inside `logs/`. NuciLog creates parent directories and rotates retained files on write.

## Operations, statuses, and fields

Every record carries a collector operation and an `OperationStatus` such as `Started`, `InProgress`, `Success`, or `Failure`. Operations include account retrieval, image resolution, image download, image execution, image retention, and general collector activity. Structured fields include the repository, the tag, the platform, the digest, the layer number and count, the byte count, the exit code, the retry interval, the removed image count, and the device name.

## Sensitive data

The orchestrator API key and account password must not be logged. The account e-mail is recorded through a sensitive structured field, and the device name is recorded in account-retrieval records; changes to logging must preserve the privacy policy and avoid adding passwords or tokens.

## Failure semantics

A log write is configured to be tolerated. Logging failure must not terminate downloading, extraction, or process supervision.
