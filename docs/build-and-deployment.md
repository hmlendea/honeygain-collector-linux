# Build and deployment

## Local build

The requirement is the .NET 10 SDK. The host project targets `net10.0`.

```bash
dotnet build HoneyGain.Collector.Linux.slnx -c Release
dotnet publish HoneyGain.Collector.Linux/HoneyGain.Collector.Linux.csproj -c Release -r linux-x64 --self-contained
```

The release helper publishes the `linux-arm`, `linux-arm64`, and `linux-x64` runtime identifiers as self-contained archives.

## Continuous integration

`.github/workflows/dotnet.yml` determines the .NET major version from the host project, restores, and builds the solution on pushes and pull requests to `master`.

`.github/workflows/security.yml` checks for vulnerable packages, runs CodeQL analysis over the C# source, and publishes results to code scanning on pushes, pull requests, and a weekly schedule.

`.github/workflows/github-release.yml` publishes the Linux release archives when a GitHub release is published. It derives the version from the release tag and attaches the archives produced by the shared release helper to that release.

## Runtime deployment

Extract the release archive on the host, edit `appsettings.json`, and run the executable directly or under a service manager. The application stores its images and log beside the executable, or below `storageDirectory` when that setting is present, and deleting that directory removes the local artefacts.
