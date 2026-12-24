# AQTO — AI Quantity Takeoff

**AQTO** is a Vietnamese-first AI engineering workspace connecting CAD drawing workflows, quantity takeoff, construction norms, estimating, and coordinated AI execution.

> Status: Active engineering. The existing AutoCAD MCP connection is the initial CAD execution path; AQTO's dedicated local agent and quantity-takeoff engine are being developed.

## Project goals

- Connect to a locally running AutoCAD 2024 installation through a controlled local agent and the existing AutoCAD MCP integration.
- Read drawing structure, layers, entities, blocks, attributes, geometry, and measurements.
- Carry out user-requested CAD creation and modification directly in the connected drawing.
- Extract quantities from CAD/PDF drawings and produce traceable quantity tables.
- Look up work-item codes, resource compositions, and construction norms.
- Support estimate preparation and technical/regulatory review.
- Coordinate GPT and Claude, with Dự toán F1 integration where the available interfaces permit it.

## Operating principle

**The operator assigns the task; the AI team performs it in the connected tools; the operator controls scope and reviews the result.**

When a task clearly authorizes CAD work, AI agents may read, create, edit, move, transform, delete, save, and verify CAD objects as reasonably necessary to complete that task. Agents should not turn executable work into instructions for the operator to perform manually when the connected tools can do it.

A task grants authority only within its stated and reasonably implied scope. Unrelated changes are not authorized. Ambiguous, broad, destructive, or irreversible actions require clarification or an appropriate preview/confirmation. Use backups or rollback where supported, and verify actual drawing state after mutations.

See [ADR-0001: User-directed AI execution in AutoCAD](docs/decisions/ADR-0001-ai-directed-cad-execution.md).

## Architecture baseline

```text
AQTO Desktop (Vietnamese UI)
        |
        v
Collaboration Engine
  |       |        |
 GPT    Claude   Dự toán F1
        |
        v
AQTO Local Agent (Windows)
        |
        v
AutoCAD Connector / existing AutoCAD MCP
        |
        v
AutoCAD 2024
```

The Local Agent is the permission and audit boundary between AI services and the user's workstation. It exposes explicit CAD capabilities and must not provide unrestricted general-purpose access to local files or the workstation.

## Collaboration modes

1. **Sequential review** — one agent prepares work; another reviews it.
2. **Parallel comparison and synthesis** — agents work independently; AQTO compares and consolidates results.
3. **Full collaboration** — agents coordinate within explicitly assigned task scopes, with operator visibility, conflict prevention, and stop control.

All modes must retain an audit trail and a clear stop mechanism. Conflicting edits to one drawing must be serialized or coordinated.

## Safety and change-control rules

- The `main` branch is the release baseline. Direct development changes and autonomous merges are prohibited by project policy.
- Development takes place on `develop` and isolated `feature/*` branches or worktrees.
- The operator must approve changes before they are merged into `main`.
- CAD operations are authorized by the user's task scope; do not change unrelated objects or drawings.
- Use backups, undo/rollback, previews, and post-edit read-back verification as appropriate to the operation.
- Log agent actions, tool calls, drawing changes, approvals, and failures.
- Keep API keys, passwords, F1 credentials, private drawings, and confidential business data out of this public repository.
- Use environment variables or a local secrets store for credentials. Commit only safe example configuration such as `.env.example`.

## Delivery phases

- **Discovery and connectivity:** inventory the current AutoCAD MCP, AQTO source, and F1 interfaces; prove reliable connection and read-back.
- **CAD execution:** normalize entities and geometry; implement typed read/write operations, task-scoped authorization, preview/rollback, audit, and verification.
- **AI collaboration:** provider-neutral task/result contracts, OpenAI and Anthropic adapters, sequential review, parallel synthesis, full collaboration, cost/timeout/retry handling, and secret redaction.
- **Desktop operator interface:** Vietnamese-first workspace, task chat, agent timeline, CAD preview/selection context, approval queue, change diff, logs, diagnostics, settings, and emergency stop.
- **Quantity takeoff and estimating:** CAD geometry takeoff, PDF/page-region workflow, traceable quantity table, norms/code lookup, F1 exchange after interface verification, estimate reconciliation, and regulatory checks.
- **Packaging and release:** installer, signed artifacts, versioned configuration, crash recovery, offline/local-only policy, documentation, security review, and backup/restore test.

## Current repository status

- Existing AutoCAD MCP 1.6.0 and the ChatGPT tunnel are the initial integration path; the tunnel/connector and live AutoCAD tool surface must be verified in the target ChatGPT workspace before claiming end-to-end availability.
- `src/AQTO.LocalAgent` has previously been identified as a diagnostic scaffold, not the existing AutoCAD MCP implementation.
- The repository's roadmap is maintained in `docs/ROADMAP.md`.
- The current tunnel setup PR is separate from the AI-directed CAD execution work.

## License

No license has been selected yet. Until one is added, do not assume that this repository grants permission to reuse, modify, or redistribute its contents.
