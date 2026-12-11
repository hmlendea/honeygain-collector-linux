# Settings and persistence

The configuration is bound from the `collectorSettings` section of `appsettings.json` with case-insensitive camelCase keys, so an absent or partial file still produces a valid configuration from the compiled defaults. The collector never rewrites the file; the operator owns it. The downloaded images and the logs are written below `storageDirectory` when it is set, and below the executable directory otherwise.
