# Image resolution and extraction

1. `RegistryClient.RequestAccessTokenAsync` obtains an anonymous pull token.
2. `RegistryClient.ResolveManifestAsync` selects the platform manifest that matches the host architecture.
3. When the digest is new, `ImageCollector` requests each layer and `ImageExtractor` unpacks it into `images/linux-<architecture>-<digest>/rootfs` under the configured bounds.
4. When the digest is unchanged, the existing extraction is reused and the download is skipped.
5. The `current-image` pointer records the active image and superseded images are removed.
