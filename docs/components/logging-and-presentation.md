# Logging and diagnostics

`HoneyGainCollector.Core/Logging` owns the operations, operation statuses, structured fields, the progress record, and the `CollectorLog` that writes through NuciLog and publishes progress. NuciLog writes formatted records to the configured standard output and file destinations; the Linux host forwards only unclassified runtime output and never writes credentials.
