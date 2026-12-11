# AQTO Delivery Roadmap

## Phase 0 — inventory and design (current)

- [ ] Collect AutoCAD MCP 1.6.0 package and inspect its manifest.
- [ ] Collect current AQTO source and identify runtime/dependencies.
- [ ] Inspect AcadMcpBridge source or binary metadata, if present.
- [ ] Record AutoCAD 2024 build, installed SDK/API references, and Windows version.
- [ ] Inventory Dự toán F1 version and supported import/export surfaces.
- [ ] Define sanitized sample drawings and expected read-only outputs.
- [ ] Produce compatibility and risk report.
- [ ] No changes to existing installations, drawings, or source projects.

**Exit gate:** architecture and integration method reviewed by the user; read-only test plan agreed.

## Phase 1 — local connectivity proof

- [ ] Start AQTO Local Agent on loopback.
- [ ] Verify authenticated health and capability endpoints.
- [ ] Detect AutoCAD process without changing drawings.
- [ ] Read active drawing identity and units through a verified connector.
- [ ] Read layer list and bounded entity summary.
- [ ] Store audit events and connector errors.
- [ ] Test unavailable AutoCAD, locked drawing, invalid token, and timeout cases.

**Exit gate:** reproducible read-only test passes on the user's Windows machine.

## Phase 2 — CAD read and controlled editing

- [ ] Normalize supported entity types and geometry.
- [ ] Add layer/block/measurement read tools.
- [ ] Design typed command schemas and validation.
- [ ] Add preview/diff before mutation.
- [ ] Add approval gate, undo/rollback, and audit evidence.
- [ ] Test on disposable copies only.

**Exit gate:** user approves mutation workflow after read-only stability.

## Phase 3 — collaboration engine

- [ ] Provider-neutral task and result contracts.
- [ ] OpenAI adapter.
- [ ] Anthropic adapter.
- [ ] Sequential review mode.
- [ ] Parallel comparison/synthesis mode.
- [ ] Full collaboration mode with scopes, stop control, and logs.
- [ ] Cost, timeout, retry, and rate-limit handling.
- [ ] Secret storage and redaction.

**Exit gate:** provider tests pass with user-owned credentials stored locally.

## Phase 4 — desktop operator interface

- [ ] Vietnamese-first desktop shell.
- [ ] Project/task workspace.
- [ ] Chat and agent activity timeline.
- [ ] CAD preview and selection context.
- [ ] Approval queue and change diff.
- [ ] Logs, diagnostics, settings, and emergency stop.

**Exit gate:** operator can inspect, approve, cancel, and audit all actions.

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

All implementation work occurs on `develop` or isolated `feature/*` branches. `main` is release-only and requires explicit user approval before merge. Do not use production drawings for initial tests.
