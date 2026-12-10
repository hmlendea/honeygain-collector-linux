# User operations

## Configure

Edit `appsettings.json` beside the executable and set the `deviceName`, `orchestratorUrl`, and `orchestratorApiKey` values under the `collectorSettings` section.

## Run

Run the executable. The collector resolves the latest image, extracts it when the digest changed, and supervises the extracted program until `Ctrl+C`.

## Observe

Read `logs/collector.log` or the standard error stream to follow the resolution, the download, the extracted size, the program output, the exit codes, and the retries.

## Maintain

Delete the `images/` directory to force a fresh download, or delete the whole collector directory to remove every local artefact.
