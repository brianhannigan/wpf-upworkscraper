# Security Policy

## Reporting a vulnerability
If you discover a security issue, please avoid filing a public GitHub issue with sensitive details.

Instead, open a GitHub issue titled **"Security"** with a high-level description, or contact the maintainer via a private channel.

## Secrets
This repo is designed to keep secrets local:
- App settings are stored in the user profile (AppData)
- `.gitignore` blocks common credential artifacts (`.env`, tokens, outputs)

Do not commit tokens or customer data.
