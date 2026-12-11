# Phase 0 — Read-only Discovery Checklist

This checklist is the working record. Mark an item complete only after inspecting the actual artifact or installation.

## Required inputs

| Input | Status | Notes |
|---|---|---|
| AutoCAD 2024 build/version | Awaiting user environment | Record exact product build and Windows version |
| AutoCAD MCP 1.6.0 package | Awaiting file | Need original `.mcpb` package |
| Current AQTO source | Awaiting source/ZIP/repository | Identify language, runtime, dependencies |
| AcadMcpBridge source/DLL | Unknown | Inspect if supplied |
| Dự toán F1 version | Partially described | Verify import/export/API options |
| Sample DWG | Awaiting sanitized sample | Use disposable copy |
| Sample PDF | Optional | Use sanitized sample |
| GPT/Claude access | Not verified | Never share API keys in chat or repository |

## Inspection procedure

1. Preserve originals; work on copies.
2. Record file hashes and package versions.
3. Inspect manifests, declared tools, transport, permissions, and dependencies.
4. Identify network listeners and local ports only from package documentation/configuration.
5. Verify whether read-only drawing queries are supported.
6. Map every capability to evidence from package/source/runtime.
7. List unknowns and blockers; do not infer undocumented behavior.
8. Prepare a read-only test with expected outputs and failure cases.

## Acceptance record

- [ ] AutoCAD process detection is repeatable.
- [ ] Active drawing identity can be read without modification.
- [ ] Drawing units and layer names can be read.
- [ ] Entity summary is bounded and stable.
- [ ] Local communication is authenticated and loopback-only.
- [ ] Audit log contains no secrets or full drawing payloads.
- [ ] No drawing or source file was modified during Phase 0.

## Current result

**Not yet tested on the user's workstation.** No MCP package or current AQTO source was attached to the repository at the time this checklist was created.
