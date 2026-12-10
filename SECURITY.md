# Security Policy

This policy describes how security reports for HoneyGain Collector Linux are received, validated, and disclosed, and which release channels currently receive maintenance. Only the latest release from the supported channels is maintained.

## 📑 Table of Contents

- [Supported Versions](#supported-versions)
- [Reporting a Vulnerability](#reporting-a-vulnerability)
- [Scope](#scope)
- [Disclosure Policy](#disclosure-policy)
- [Automated Security Scanning](#automated-security-scanning)

## 🛡️ Supported Versions

Use this table to indicate which project versions currently receive security maintenance.

| Version | Distribution Channel | Supported |
|---------|--------------------|-----------|
| Latest version | GitHub Releases | ✅ |
| Latest version | Unofficial third-party distribution channels | ❌ |
| Preceding versions | Any distribution channel | ❌ |

## 🚨 Reporting a Vulnerability

Please do not disclose suspected vulnerabilities publicly before maintainers have had an opportunity to validate and remediate them.

To report a vulnerability:
- [GitHub Security Advisories](https://github.com/hmlendea/honeygain-collector-linux/security/advisories)
- Contact the maintainers directly

## 📌 Scope

The original maintainers are not responsible for changes, modifications, or security issues introduced by downstream forks.

The subsequent report categories are in scope for this repository:
- The bounded extraction of registry layers, including path traversal, unbounded resource use, and archive validation bypasses.
- The handling of the orchestrator API key and the retrieved account credentials in memory, arguments, environment variables, and logs.
- The native execution of the extracted, publisher-controlled program with the privileges of the collector user.
- The continuous integration and release workflows, including the remotely retrieved release helper.

The subsequent categories are out of scope unless explicitly stated to the contrary:
- Vulnerabilities in the published HoneyGain image or in the HoneyGain service, which are owned by their respective publishers.
- The conduct of a HoneyGain account, including its terms of service and any enforcement action.
- Misconfiguration on the host, such as an exposed settings file, world-writable directories, or a compromised service account.
- Issues that require an already-compromised host or an attacker with administrative access.

## 📢 Disclosure Policy

This project follows coordinated disclosure:
1. Vulnerabilities are investigated privately.
2. A remediation plan is prepared and validated.
3. Public disclosure is published after a fix, mitigation, or agreed risk decision is available.
4. Credit is attributed in accordance with reporter preference and project policy.

## 🔍 Automated Security Scanning

This repository runs automated security scans on every push and pull request to `master` and on a weekly schedule. The scan includes:
- **Vulnerable package analysis** checks the dependency graph, including transitive packages, for known advisories.
- **CodeQL analysis** performs static analysis of the C# source for security-relevant defects.

Results are published to the [Security](https://github.com/hmlendea/honeygain-collector-linux/security) tab and the [Actions](https://github.com/hmlendea/honeygain-collector-linux/actions/workflows/security.yml) workflow page.
