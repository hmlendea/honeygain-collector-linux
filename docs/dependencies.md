# Dependencies

## Project dependencies

The Linux host references the core project. The test projects reference the core project. The architecture-test project embeds the production and test sources so its Roslyn conventions inspect the repository as built.

## Direct packages

| Package | Project | Purpose |
|---|---|---|
| `NuciAPI.Client` 1.2.4 | Core | Account-assignment API requests. |
| `NuciLog.Core` 3.1.2 | Core | Logging abstractions. |
| `NuciLog` 1.2.5 | Host and integration tests | File logger and test logging. |
| `NuciWeb.HTTP` 1.7.2 | Host | Configured HTTP client creation. |
| `System.Formats.Tar` | Core framework | OCI layer archive reading. |
| `TngTech.ArchUnitNET.NUnit` 0.13.5 | Architecture tests | Dependency and architecture rules. |
| `Microsoft.CodeAnalysis.CSharp` 5.12.0 | Architecture tests | Source and semantic convention analysis. |
| `NUnit` 5.0.0 | Test projects | Test framework. |
| `Moq` 4.21.0 | Unit tests | Test doubles. |

The collector has no bundled native libraries; the extracted program runs directly on the host.
