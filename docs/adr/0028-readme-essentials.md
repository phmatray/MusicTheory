---
id: 28
title: README essentials
status: accepted
date: 2026-12-08
deciders:
- Philippe Matray
tags:
- subject:docs
---

# README essentials

## Context and Problem Statement

A visitor judges a repository by its README. readme-forge scored eleven essentials and enforced them through its harmonize runs; once it is archived, nothing would.

## Decision Outcome

Every README carries the eleven essentials: banner or logo, badges, table of contents, features, tech stack, install, usage or getting started, code blocks, roadmap, contributing and license.

The decision applies to every repository: no scope key (`stack`, `kind`, `owner`, `visibility`, `repos`, `except`) can say that a repository is young or carries a topic, so the two exemptions are enforced by the check, not by a scope:

- **Grace period.** A repository created less than 30 days ago is not judged.
- **Opt-out.** A repository carrying the `forge-ignore` topic is not judged.

```virgil
checks:
  - builtin: readme-essentials
```

## Consequences

- Ported from readme-forge `detect()`; the 21-feature richness score is not.
- A repository listed in `Virgil:Exclude` is never judged.
