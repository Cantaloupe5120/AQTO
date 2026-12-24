# AQTO Delivery Roadmap

## Phase 0 — inventory and design

- [x] Establish architecture baseline and task-directed AI execution principle.
- [ ] Inventory AutoCAD MCP 1.6.0 package, manifest, tools, and Bridge behavior.
- [ ] Inventory AQTO source, runtime, and dependencies.
- [ ] Inspect AcadMcpBridge source or binary metadata, if present.
- [ ] Record AutoCAD 2024 build, installed SDK/API references, and Windows version.
- [ ] Inventory Dự toán F1 version and supported import/export surfaces.
- [ ] Define sanitized sample drawings and expected verification outputs.
- [ ] Produce compatibility and risk report.

**Exit gate:** connector capabilities and risks are documented; local connection and test plan are agreed.

## Phase 1 — local connectivity and CAD read/write proof

- [x] Establish the existing AutoCAD MCP tunnel launch path and local health checks (workspace connector discovery and live CAD calls still require verification in the target session).
- [ ] Verify authenticated health and capability endpoints.
- [ ] Detect AutoCAD process and active drawing.
- [ ] Read drawing identity, units, layers, bounded entity summary, and blocks.
- [ ] Verify IPC request/result/receipt correlation, timeout, stale pending recovery, and concurrency behavior.
- [ ] Exercise a minimal create-read-verify-edit-read-verify cycle on a disposable drawing.
- [ ] Record audit events, operation IDs, before/after state, and connector errors.
- [ ] Test unavailable AutoCAD, locked drawing, invalid token, timeout, duplicate request, and interrupted operation.

**Exit gate:** repeatable read/write CAD operations and read-back verification pass on a disposable drawing; no production drawing is used for initial mutation tests.

## Phase 2 — CAD understanding and controlled execution

- [ ] Normalize supported entity types, properties, coordinates, and geometry.
- [ ] Complete entity, block, attribute, layer, and measurement read tools.
- [ ] Implement typed create/edit/move/transform/delete schemas.
- [ ] Validate coordinates, units, object handles, layer constraints, and drawing context.
- [ ] Add task-scoped authorization and operation preview where appropriate.
- [ ] Add backup/undo/rollback and audit evidence.
- [ ] Verify all mutations by reading the resulting drawing state.
- [ ] Test on disposable copies and benchmark geometry calculations.

**Exit gate:** supported CAD operations work reliably within user-assigned task scopes, with verification and recovery evidence.

## Phase 3 — collaboration engine

- [ ] Provider-neutral task and result contracts.
- [ ] OpenAI adapter.
- [ ] Anthropic adapter.
- [ ] Sequential review mode.
- [ ] Parallel comparison/synthesis mode.
- [ ] Full collaboration mode with scopes, conflict prevention, stop control, and logs.
- [ ] Cost, timeout, retry, and rate-limit handling.
- [ ] Secret storage and redaction.

**Exit gate:** provider tests pass with user-owned credentials stored locally; parallel agents cannot silently conflict on the same drawing.

## Phase 4 — desktop operator interface

- [ ] Vietnamese-first desktop shell.
- [ ] Project/task workspace.
- [ ] Chat and agent activity timeline.
- [ ] CAD preview and selection context.
- [ ] Approval/clarification queue and change diff.
- [ ] Logs, diagnostics, settings, and emergency stop.

**Exit gate:** operator can assign work, inspect progress, cancel, and audit all actions.

## Phase 5 — quantity takeoff and estimating

- [ ] CAD geometry takeoff.
- [ ] PDF/page-region takeoff workflow.
- [ ] Quantity table with entity/page traceability.
- [ ] Norm/code lookup with source/version provenance.
- [ ] Dự toán F1 exchange after interface verification.
- [ ] Estimate generation and reconciliation.
- [ ] Legal/regulatory checks with effective dates and jurisdiction.
- [ ] Local material price datasets with update provenance.

**Exit gate:** benchmark against manually verified sample projects.

## Phase 6 — packaging and release

- [ ] Installer and signed release artifacts.
- [ ] Versioned configuration and migration.
- [ ] Crash recovery and diagnostic bundle.
- [ ] Offline/local-only operation policy.
- [ ] User documentation and release checklist.
- [ ] Security review and backup/restore test.

## Change control

All implementation work occurs on `develop` or isolated `feature/*` branches. `main` is release-only and requires explicit operator approval before merge. Initial mutation tests use disposable drawings. A successful tool response alone is not enough to claim a CAD edit succeeded; read the resulting state back.
