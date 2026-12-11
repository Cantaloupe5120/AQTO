# AQTO System Architecture

## 1. Purpose

AQTO is a Windows-first engineering desktop application for CAD drawing assistance, quantity takeoff, construction norms, estimating, and review. The system combines AI reasoning with deterministic engineering tools. AI output is always traceable to drawing evidence, source data, and user approvals.

## 2. Logical components

| Component | Responsibility | Trust boundary |
|---|---|---|
| AQTO Desktop | Vietnamese operator UI, task review, approvals, CAD preview | User workstation |
| Collaboration Engine | Task routing, sequential review, parallel comparison, full collaboration | Application service |
| AI Provider adapters | OpenAI and Anthropic API calls; normalize results | External services |
| Dự toán F1 adapter | Supported import/export or documented integration only | External application |
| AQTO Local Agent | Local permission gate, command validation, audit log | Windows workstation |
| AutoCAD connector | Read/draw/edit through supported AutoCAD API or verified MCP interface | AutoCAD process |
| Quantity engine | Geometry calculations, takeoff rules, unit conversion | Deterministic core |
| Evidence store | Drawing references, source versions, calculation lineage | Local project data |

## 3. Data flow

1. Operator creates a task and selects the drawing/project scope.
2. AQTO reads metadata and permitted geometry through the Local Agent.
3. Deterministic tools calculate measurements and quantities where possible.
4. AI providers may classify, explain, suggest, or review; they do not silently commit drawing changes.
5. AQTO presents proposed changes and evidence to the operator.
6. Local Agent validates authorization and command schema.
7. Approved commands execute through the verified AutoCAD connector.
8. Results, before/after state, approvals, and errors are recorded.

## 4. Collaboration modes

- **Sequential review:** one provider drafts; another reviews; AQTO reconciles disagreements.
- **Parallel synthesis:** providers independently analyze the same bounded input; AQTO compares claims and evidence.
- **Full collaboration:** providers exchange scoped outputs through the orchestration engine. The operator can pause or stop the task at any time.

Provider disagreement must remain visible. AQTO must not manufacture consensus.

## 5. AutoCAD integration strategy

The existing AutoCAD MCP 1.6.0 package and any AcadMcpBridge source must be inventoried before selecting an integration method. Do not assume undocumented endpoints, command names, message formats, or runtime dependencies.

Preferred integration order:
1. Inspect package manifest, declared tools, transport, configuration, and license.
2. Verify whether it already exposes the required read-only drawing operations.
3. Identify whether a supported local bridge/API is available.
4. Build a narrow adapter around verified interfaces.
5. Add drawing mutations only after read-only tests and explicit approval gates.

AutoCAD 2024's managed API/runtime requirements must be checked against the actual installed SDK and target machine before creating a plugin. Keep the Local Agent runtime separate from any AutoCAD-hosted plugin if their target frameworks differ.

## 6. Deterministic quantity engine

The quantity engine owns units, geometry, formulas, rounding policy, and provenance. AI may propose interpretations but must not replace deterministic calculations. Every quantity record should retain:
- drawing and revision identifier;
- source entity handles or page/region references;
- measurement method and formula version;
- source units and normalized units;
- calculated value and rounding policy;
- manual overrides with author, timestamp, and reason.

## 7. F1 and regulatory data

Dự toán F1 integration remains an interface-discovery item. Do not scrape, automate credentials, or assume APIs exist. Prefer documented import/export formats and user-authorized workflows.

Norms, legal documents, local price data, and effective dates must be versioned. Every estimate item should record the source document, revision/effective date, location, and any coefficient applied.

## 8. Reliability and recovery

- Use idempotency keys for commands that may be retried.
- Require explicit confirmation for destructive or bulk operations.
- Capture pre-change state when practical.
- Provide cancellation and a clear stop control.
- Use AutoCAD undo/transaction support where verified.
- Mark partial failures; never report a command as successful without connector confirmation.

## 9. Deployment topology

Development and AI orchestration may use cloud services. Access to AutoCAD, drawings, credentials, and local F1 data stays behind the Windows Local Agent. The agent binds only to loopback by default. Remote access requires a separately reviewed security design.

## 10. Current implementation boundary

Phase 0 is read-only discovery. The repository scaffold does not yet establish a live AutoCAD connection, F1 integration, or working quantity extraction. These require the user's actual package, source tree, installation details, and test drawings.
