# Contributing to AQTO

## Branch workflow

- `main`: release baseline; no direct development commits.
- `develop`: integration branch for reviewed work.
- `feature/<short-name>`: isolated feature implementation.
- `fix/<short-name>`: isolated defect correction.

Open pull requests into `develop` for normal development. A release pull request from `develop` to `main` requires explicit owner approval.

## Before submitting

1. Keep changes within the agreed task scope.
2. Never commit credentials, private drawings, estimates, or customer data.
3. Add or update tests for executable behavior.
4. Document assumptions and any unverified integration points.
5. Include screenshots/log excerpts only after redacting sensitive data.
6. State what was actually tested and on which environment.

## CAD change policy

Test first on disposable drawing copies. Every mutation feature must define its scope, preview, approval step, expected result, failure behavior, and undo/rollback strategy.
