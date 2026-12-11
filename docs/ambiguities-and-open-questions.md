# Ambiguities and open questions

- The release documentation mentions a service-manager unit that ships with the release; the repository currently documents a systemd example in README.md without committing a unit file. Reconcile this in a separate change.
- The release helper is retrieved remotely; the exact archive contents should be verified against the helper output after the first release.
- The startup window is a fixed 20 seconds. Whether it should be configurable is an open question.
- No public HTTP controller API is present, so `docs/api-reference/` is intentionally not generated.
