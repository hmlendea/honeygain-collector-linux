# Settings and persistence

`JsonSettingsStore` reads `collector-settings.json` with case-insensitive camelCase keys and merges it over the compiled defaults, so an absent, partial, or malformed file still produces a valid configuration. The collector never rewrites the file; the operator owns it.
