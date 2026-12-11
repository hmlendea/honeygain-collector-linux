# Logging

## Framework and destination

`LinuxCollectorRuntime` configures `NuciLogger` with info-level minimum logging, file output, tolerated write failures, and `logs/collector.log` as the destination. Up to seven retained log files are configured by the runtime.

## Operations and fields

Operations include account retrieval, image resolution, image download, image execution, image retention, and general collector activity. Structured fields include the repository, the tag, the platform, the digest, the layer number and count, the byte count, the exit code, the retry interval, the removed image count, and the device name.

## Sensitive data

The orchestrator API key and account password must not be logged. The account e-mail is recorded through a sensitive structured field, and the device name is recorded in account-retrieval records; changes to logging must preserve the privacy policy and avoid adding passwords or tokens.

## Failure semantics

A log write is configured to be tolerated. Logging failure must not terminate downloading, extraction, or process supervision.
