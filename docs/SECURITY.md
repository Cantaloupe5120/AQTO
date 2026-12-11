# AQTO Security and Permission Model

## Data classification

- **Secrets:** API keys, F1 credentials, tokens, signing keys. Never commit.
- **Confidential project data:** DWG/PDF drawings, estimates, customer data, internal price databases. Keep local unless the user explicitly authorizes transfer.
- **Operational metadata:** process status, connector version, sanitized error codes. Minimize and redact.
- **Public project files:** source code, architecture docs, synthetic fixtures, examples without credentials.

## Local Agent

- Bind to `127.0.0.1` by default; do not listen on LAN interfaces.
- Require a locally configured bearer token for operational endpoints.
- Do not expose arbitrary shell, filesystem, AutoCAD command-line, or unrestricted scripting endpoints.
- Use strict typed request schemas and allowlists.
- Enforce request size, timeout, and rate limits.
- Redact credentials and drawing content from logs.
- Rotate local tokens and store them outside the repository.
- Treat all AI-generated commands as untrusted proposals.

## Authorization tiers

1. **Read-only:** process status, drawing metadata, layers, bounded entity summaries.
2. **Non-destructive preview:** proposed geometry and calculated changes, not applied.
3. **Approved mutation:** narrowly scoped changes after user confirmation.
4. **Bulk/destructive mutation:** separate confirmation, explicit scope, backup/undo plan.

The default is read-only. No agent may grant itself a higher tier.

## AI provider controls

- Send only the minimum required context.
- Do not send private drawings or credentials unless the user explicitly enables that workflow.
- Keep provider keys in local secret storage or environment variables.
- Redact secrets from prompts, logs, crash reports, and issue templates.
- Validate model output against schemas before use.
- AI output cannot bypass Local Agent authorization.

## Audit requirements

Record timestamp, operator/task ID, actor/provider, requested action, scope, approval state, connector response, result status, and error category. Avoid storing full drawing content or secrets in audit records.

## Public repository hygiene

- Ignore `.env`, user settings, local databases, DWG/PDF/backup files, and build output.
- Commit only `.env.example` with placeholder values.
- Review files before every push.
- Do not upload real project drawings as test fixtures.

## Incident response

On suspected credential exposure: revoke/rotate the affected credential, inspect repository history and logs, remove exposed data where possible, and notify affected service owners. Rewriting Git history does not replace credential rotation.
