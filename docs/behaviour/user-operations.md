# User operations

## Configure

Set `deviceName`, `url`, and `apiKey` under `orchestrator` in `appsettings.json`. Set the matching image `deviceName` under `imageRuntimeSettings`.

## Run

Run the executable. It resolves the image, extracts a changed digest, and supervises the extracted program until `Ctrl+C`.

## Maintain

Delete `images/` to force a fresh download, or delete the storage directory to remove local artefacts.
