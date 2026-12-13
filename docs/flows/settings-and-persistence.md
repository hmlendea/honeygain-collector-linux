# Settings and persistence

Configuration is bound from the `imageRuntimeSettings` section of `appsettings.json` with case-insensitive camelCase keys. The collector does not rewrite the file. Images and logs are stored below `storageDirectory` when set, or below the executable directory otherwise.
