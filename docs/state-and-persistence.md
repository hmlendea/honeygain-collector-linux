# State and persistence

The collector stores state below the directory that contains the executable:

```text
collector/
├── appsettings.json
├── images/
│   ├── current-image
│   └── linux-<architecture>-<digest>/rootfs/
└── logs/
    └── honeygain-collector-linux.log*
```

The configuration is bound at start-up from `appsettings.json` and is never rewritten by the collector. The images and the logs are written below `storageDirectory` when it is set, and below the executable directory otherwise. Images are immutable per manifest digest during a run and are retained one at a time after a successful update. The pointer is written after extraction and launch preparation. Logs are append-oriented and rotated by the logger. Runtime progress is process memory only and is cleared when the process stops.
