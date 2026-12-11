# AQTO — AI Quantity Takeoff

**AQTO** is a planned desktop engineering assistant that connects CAD drawing workflows, quantity takeoff, construction norms, estimating, and AI collaboration.

> Status: Phase 0 — discovery and architecture baseline. No production code has been introduced yet.

## Project goals

- Connect to a locally running AutoCAD 2024 installation through a controlled local agent and the existing AutoCAD MCP integration.
- Read drawing structure, layers, entities, geometry, and measurements.
- Support user-approved drawing creation and modification.
- Extract quantities from CAD/PDF drawings and produce traceable quantity tables.
- Look up work-item codes, resource compositions, and construction norms.
- Support estimate preparation and technical/regulatory review.
- Coordinate GPT and Claude, with Dự toán F1 integration where the available interfaces permit it.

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

The Local Agent is the permission boundary between cloud/AI services and the user's workstation. AI services must not gain unrestricted access to local files or AutoCAD.

## Collaboration modes

1. **Sequential review** — one agent prepares work; another reviews it.
2. **Parallel comparison and synthesis** — agents work independently; AQTO compares and consolidates results.
3. **Full collaboration** — agents coordinate within explicitly granted task scopes, with operator visibility and control.

All modes must retain an audit trail and a clear stop mechanism.

## Safety and change-control rules

- The `main` branch is designated as the release baseline. Direct development changes and autonomous merges are prohibited by project policy. GitHub branch protection settings have not yet been enabled and must be configured separately.
- Development takes place on `develop` and isolated `feature/*` branches or worktrees.
- A user must approve changes before they are merged into `main`.
- No destructive CAD operation without explicit user approval and an undo/rollback path.
- Log agent actions, tool calls, drawing changes, approvals, and failures.
- Keep API keys, passwords, F1 credentials, private drawings, and confidential business data out of this public repository.
- Use environment variables or a local secrets store for credentials. Commit only safe example configuration such as `.env.example`.

## Phase 0 — read-only discovery

Phase 0 is limited to inventory, compatibility checks, and documentation. It must not modify the existing AQTO source, AutoCAD MCP installation, AutoCAD drawings, or the user's `main` branch.

### Inputs to inventory

- AutoCAD 2024 version and local installation details.
- Existing AutoCAD MCP 1.6.0 package and its configuration.
- Current AQTO source tree and runtime, if available.
- Dự toán F1 version and supported integration surface.
- Available GPT and Claude API access/configuration (never publish secrets).
- Existing estimating datasets, sample drawings, and test materials (use sanitized copies).

### First technical milestone

A local, read-only connection test that can:

1. Detect whether AutoCAD is running.
2. Identify the active drawing.
3. Read drawing units, layers, and a limited entity summary.
4. Return structured results to AQTO.
5. Record the operation in an audit log.

No drawing edits are part of this milestone.

## Planned repository layout

```text
AQTO/
├── README.md
├── docs/
│   ├── architecture/
│   ├── decisions/
│   ├── phase-0/
│   └── security/
├── app/
├── core/
├── local-agent/
├── autocad-connector/
├── ai-providers/
│   ├── openai/
│   └── anthropic/
├── f1-integration/
├── cad-engine/
├── quantity-takeoff/
├── tests/
└── .github/
    └── workflows/
```

This is a target layout, not a claim that these components already exist. Directories will be added when their contents are ready.

## Current decisions

| Area | Decision |
|---|---|
| CAD baseline | AutoCAD 2024 |
| Existing bridge | AutoCAD MCP 1.6.0; inspect before changing |
| AI providers | OpenAI + Anthropic |
| Estimating integration | Dự toán F1, subject to interface discovery |
| User interface | Desktop application, Vietnamese-first |
| Local execution | Windows Local Agent |
| Collaboration | Sequential, parallel synthesis, full collaboration |
| Main branch | No autonomous commits, edits, or merges |
| Phase 0 | Read-only discovery; no existing code modifications |

## Current status and next steps

1. Establish this architecture baseline.
2. Create the `develop` branch.
3. Collect the existing MCP package, AQTO source, and safe F1 integration details.
4. Complete Phase 0 inventory and compatibility report.
5. Propose Phase 1 implementation only after review and approval.

## License

No license has been selected yet. Until one is added, do not assume that this repository grants permission to reuse, modify, or redistribute its contents.
