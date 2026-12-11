# Logging and diagnostics

`HoneyGainCollector.Core/Logging` owns the operations, the structured fields, the progress record, and the `CollectorLog` that writes through NuciLog and publishes progress. The Linux host forwards the same records to the standard streams and never writes credentials.
