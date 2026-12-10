# Integrations

| Integration | Direction | Purpose | Required |
|---|---|---|---|
| Docker Registry HTTP API v2 | Outbound | Anonymous token, manifest resolution, and layer downloads. | Yes |
| HoneyGain gatherers orchestrator | Outbound | Assigns account credentials to the configured device name. | Yes |
| HoneyGain program in the image | Child process | Runs the gathered account workload. | Yes |
| Host networking | Local platform | DNS resolution and HTTPS egress. | Yes |

Registry requests use HTTPS and bearer authentication after the anonymous token request. The orchestrator request is sent through `NuciAPI.Client` with a bearer API key and a client identifier, and its response is the `GetAccountByDeviceResponse` contract of the orchestrator. The collector does not implement a public HTTP server or controller API.
