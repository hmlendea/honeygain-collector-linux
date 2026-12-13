# Image resolution and extraction

1. `RegistryClient` obtains a pull token and resolves the platform manifest.
2. `ImageRunner` downloads and extracts layers through `ImageExtractor` when the digest is new.
3. `ImageRuntimePaths` stores the extracted root under `images/linux-<architecture>-<digest>/rootfs`.
4. `LocalImageInventory` retains the active image and removes superseded versions.
