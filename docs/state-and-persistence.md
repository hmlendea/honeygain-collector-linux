# State and persistence

The collector stores state below the directory that contains the executable:

```text
collector/
├── collector-settings.json
├── images/
│   ├── current-image
│   └── linux-<architecture>-<digest>/rootfs/
└── logs/
    └── collector.log*
```

The settings are read at start-up and are never rewritten by the collector. Images are immutable per manifest digest during a run and are retained one at a time after a successful update. The pointer is written after extraction and launch preparation. Logs are append-oriented and rotated by the logger. Runtime progress is process memory only and is cleared when the process stops.
