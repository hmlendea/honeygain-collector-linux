# User operations

## Configure

Set `deviceName`, `orchestratorUrl`, and `orchestratorApiKey` under `imageRuntimeSettings` in `appsettings.json`.

## Run

Run the executable. It resolves the image, extracts a changed digest, and supervises the extracted program until `Ctrl+C`.

## Maintain

Delete `images/` to force a fresh download, or delete the storage directory to remove local artefacts.
