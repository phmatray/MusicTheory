---
id: 10
title: No committed artefacts that nothing rebuilds
status: accepted
date: 2026-12-08
deciders:
- Philippe Matray
tags:
- subject:security
---

# No committed artefacts that nothing rebuilds

## Context and Problem Statement

`Ninjadog.CLI.csproj` embedded a committed `WebUI/dist` that nothing rebuilt: bumping `react-router` for CVE-2026-22030 changed the lockfile, not the binary. Committed `node_modules/` and a vendored `wwwroot/lib` without `package.json` or `libman.json` hide dependencies from Renovate the same way.

## Decision Outcome

No tracked `node_modules/`; no `wwwroot/lib` without a `package.json` or `libman.json` beside the project; no committed build output (`dist`, `build`, `.output`, `out`) that a csproj embeds unless a csproj, `Directory.Build.targets` or a workflow rebuilds the front end.

```virgil
checks:
  - builtin: committed-artefacts
```

## Consequences

- Fix by building the bundle in the csproj (an `Exec` of `npm ci && npm run build`) or in CI, and untracking the output.
- A committed `dist` that nothing embeds is not a finding.
