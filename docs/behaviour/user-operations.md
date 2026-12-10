# User operations

## Configure

Create `collector-settings.json` beside the executable with the device name, the orchestrator URL, and the orchestrator API key.

## Run

Run the executable. The collector resolves the latest image, extracts it when the digest changed, and supervises the extracted program until `Ctrl+C`.

## Observe

Read `logs/collector.log` or the standard error stream to follow the resolution, the download, the extracted size, the program output, the exit codes, and the retries.

## Maintain

Delete the `images/` directory to force a fresh download, or delete the whole collector directory to remove every local artefact.
