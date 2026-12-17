# AQTO Construction Knowledge Base

## Purpose

Provide a versioned, source-grounded knowledge base for Vietnamese construction regulations, norms, estimating references, and user-approved technical materials. The first configured source folder is supplied locally by the operator; the repository must not contain personal workstation paths or copies of private source documents.

## First local source

Configure the Windows Local Agent with an environment variable:

`AQTO_KNOWLEDGE_ROOT`

The operator's initial local value is:

`F:\\KTXD\\0. TAI LIEU THAM KHAO\\Thông tư định mức - AI`

Do not hard-code this path into the public repository, logs, telemetry, or cloud prompts. The local scanner is read-only and must not rename, move, delete, or edit source files.

## Ingestion pipeline

1. Discover files recursively and record relative path, file name, extension, size, modified time, and SHA-256.
2. Classify by document type: law, decree, circular, decision, official consolidated text, local price announcement, norm, technical standard, estimate template, and reference material.
3. Extract text and tables from PDF, DOCX, XLSX, and TXT. Preserve page/sheet/table coordinates. OCR scanned pages only when necessary and mark OCR confidence.
4. Detect document identifiers, issuing authority, issue date, effective dates, amendments, replacements, transitional clauses, appendices, work-item codes, units, resource composition, and coefficients.
5. Store immutable source metadata and extracted content in a local index. Re-index when the content hash changes.
6. Build searchable chunks by article, clause, appendix, table, and norm code. Never split a norm row from its unit and resource composition.
7. Make each answer cite the exact source, version, article/appendix/table, page or sheet, and source file hash.

## Legal validity and precedence

- Never infer that a document is currently effective from its file name or folder location.
- Maintain separate states: in-force, partially amended, superseded, expired, draft, and unverified.
- Model amendment and replacement relationships explicitly; retain historical versions for old estimate dates.
- Select applicable legal text by the estimate's reference date and jurisdiction.
- Prefer official sources (Government legal database, Ministry of Construction, official gazette, provincial authority) for status verification. Third-party legal libraries may be used for discovery, not as the sole authority for a high-impact legal conclusion.
- If status or transition rules cannot be verified, return an uncertainty warning rather than a definitive answer.
- Never silently mix norms from different versions in one estimate.

## Retrieval and AI behavior

Use retrieval-augmented generation (RAG), not model fine-tuning, as the default meaning of "AI learns these documents". GPT and Claude receive only the minimum relevant retrieved excerpts and metadata for a task. Their answers must distinguish:
- verbatim source facts;
- deterministic calculations;
- interpretation or recommendation;
- unresolved ambiguity.

The AI must not invent norm codes, material consumption, labor, machine composition, coefficients, effective dates, or page references. If no exact source is found, say so and ask for a narrower description or flag for human review.

## Norm record schema

Each extracted norm item should support:

- `norm_code`, `norm_name`, `work_category`, `unit`;
- `source_document_id`, `source_version`, `appendix`, `table_id`, `page`, `row_locator`;
- resource rows: `resource_type` (labor/material/machine), `resource_code`, `resource_name`, `unit`, `consumption`;
- conditions, notes, exclusions, and conversion/adjustment coefficients;
- extraction method, confidence, reviewer status, and source hash.

Do not flatten a resource table into a single text string if structured rows can be preserved.

## Local API proposal

Add authenticated, loopback-only endpoints after implementation and tests:

- `GET /api/v1/knowledge/status` — configured root, scan state, indexed-file count, last scan; redact absolute paths from ordinary UI responses.
- `POST /api/v1/knowledge/scan` — read-only scan; supports dry-run and explicit include/exclude patterns.
- `GET /api/v1/knowledge/search?q=...` — hybrid lexical/semantic retrieval with source locators.
- `GET /api/v1/knowledge/documents/{id}` — metadata and source-version relationships.
- `GET /api/v1/knowledge/norms/{code}` — exact norm and structured resource composition.

All endpoints require the Local Agent token. File access must be constrained to the configured root; reject traversal, symlinks escaping the root, and arbitrary path requests.

## Privacy and security

- Keep original documents and the index on the user's workstation by default.
- Do not commit source PDFs, spreadsheets, extracted private content, embeddings, credentials, or local absolute paths.
- Cloud AI calls require an explicit data-sharing policy and should transmit only relevant excerpts, not entire folders.
- Log document IDs, hashes, query IDs, and source locators; avoid logging full sensitive document contents.
- Scanning is read-only. Any future write-back or source-library mutation requires a separate user-approved feature.

## Acceptance tests

- Recursive discovery handles Vietnamese filenames and Unicode paths.
- Duplicate files are detected by SHA-256 without deleting either original.
- Re-indexing unchanged files is idempotent.
- PDF page and Excel sheet/cell locators survive extraction.
- Tables retain units and resource rows.
- Search results always include a resolvable source locator.
- Superseded and amended versions are not presented as current without date-aware validation.
- Path traversal and symlink escape attempts are rejected.
- Scan and search do not alter source files.
