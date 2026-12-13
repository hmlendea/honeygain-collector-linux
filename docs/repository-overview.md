# Repository overview

## Purpose

The repository builds a self-contained Linux console application that runs the HoneyGain image without Docker. Image-runtime behaviour is supplied by the `HoneyGain.ImageRuntime` NuGet package.

## Entry points

- `HoneyGain.Collector.Linux/Program.cs` loads settings, handles cancellation, and maps exit codes.
- `HoneyGain.Collector.Linux/LinuxCollectorRuntime.cs` composes the package services with Linux configuration and HTTP facilities.

## Project map

| Project | Target | Responsibility |
|---|---|---|
| `HoneyGain.Collector.Linux` | `net10.0` | Linux entry point and composition root. |
| `HoneyGain.ImageRuntime` | NuGet `2.0.0` | Registry, extraction, persistence, runtime, logging, and retry services. |
| `HoneyGain.Orchestrator.Client` | NuGet `1.0.0` | Typed account assignment client. |
