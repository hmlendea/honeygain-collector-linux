# Runtime services

`HoneyGain.ImageRuntime.Service` owns `ImageRunner`, which resolves, extracts, and starts one image, and `BackgroundImageRunner`, which repeats the run with the retry interval. `CredentialApplyingImageRunner` retrieves the account through `HoneyGain.Orchestrator.Client` before each run.
