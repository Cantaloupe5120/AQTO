# ADR-0001: User-directed AI execution in AutoCAD

- Status: Accepted
- Date: 2026-12-24
- Decision owner: Project operator

## Context

AQTO is an AI-assisted engineering workspace. The operator gives the task; the AI team is expected to carry out the task in the connected CAD environment, not merely inspect drawings or produce instructions for a human to execute.

The previous Phase 0 / read-only wording describes an initial discovery checkpoint. It must not be interpreted as a permanent restriction on the product's capabilities.

## Decision

When the operator gives a clear task and the relevant CAD capability is connected, authorized AI agents may:

- Read the active drawing, layers, entities, blocks, attributes, geometry, and drawing metadata.
- Create, edit, move, transform, and delete CAD objects as needed to complete the requested task.
- Save or export drawing outputs when included in the requested task.
- Read back and verify the resulting drawing state.
- Perform quantity takeoff and produce traceable reports from drawing data.

Agents should execute within the task scope without asking the operator to manually repeat operations that the connected tools can perform.

## Execution boundaries

- A user task grants authority for the operations reasonably necessary to complete that task; it is not blanket permission to change unrelated drawings or unrelated project data.
- Destructive, broad-scope, irreversible, or ambiguous operations must be previewed or clarified before execution when the request does not clearly authorize them.
- Use a backup, transaction, undo, or other rollback path where supported and proportionate to the change.
- Record the task, agent, tool operations, target drawing, outcome, and verification evidence.
- Never claim an edit succeeded until AutoCAD state has been read back or another reliable result confirms it.
- Keep secrets and private production drawings out of the public repository and logs.

## Multi-agent responsibility

ChatGPT may coordinate task decomposition and verification; Claude and other agents may analyze or independently review; Codex may implement and test software. Agents may act in parallel only when their scopes do not conflict. A single drawing mutation stream must be serialized or protected by an explicit locking/coordination mechanism.

## Git change control

- Develop on `develop` or isolated `feature/*` branches.
- Do not directly modify `main`.
- Review diffs and run relevant tests before pushing or opening a pull request.
- Merge into `main` only with the operator's explicit approval.

## Consequences

AQTO must provide a read/write CAD connector, typed mutation tools, task-scoped authorization, state verification, audit history, and practical rollback. Read-only discovery remains a useful test stage, not the product's final operating mode.
