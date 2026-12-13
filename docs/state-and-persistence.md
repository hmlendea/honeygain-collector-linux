# State and persistence

```text
collector/
├── appsettings.json
├── images/
│   ├── current-image
│   └── linux-<architecture>-<digest>/rootfs/
└── logs/
    └── honeygain-collector-linux.log*
```

The package owns image and pointer persistence. The host owns the settings file and logger composition. Storage is redirected by `storageDirectory` when configured.
