---
name: review-changes
description: Review repository changes with a bug-first mindset across code, docs, tooling, and agent assets, then report clear, testable recommendations. Use when reviewing staged, unstaged, or committed changes, a pull request or diff, or when assessing whether a change is safe to ship.
---

# Review Changes

## Focus Areas

Review all changed artifacts (code, tests, docs, decision records, tooling, and agent assets) for:

* Functional bugs and behavioral regressions.
* API/contract compatibility breaks.
* Security and data-safety risks: auth, input validation, secrets, and data exposure.
* Documentation accuracy and compliance with the documentation rules in `AGENTS.md`.
* Conflicts with a stronger source of truth.
* Significant decisions implied by the changes but not yet recorded.
* Quality-gate correctness: linters, formatters, test configs, and CI workflows.
* Agent asset consistency: descriptions, workflows, and overlap between skills.
* Reliability and performance pitfalls.
* Missing or weak tests for changed behavior.
* Maintainability concerns that materially increase risk.

## Severity

* High: likely production breakage, security issue, data loss, or major regression.
* Medium: significant risk with constrained blast radius.
* Low: minor risk or clarity issue.

## Output Format

* Findings sorted by severity, each with artifact type, file and line reference, impact, evidence, and recommendation.
* Only actionable, evidence-based findings.
* Open questions and assumptions.
* Brief summary with unverified areas and residual risks.
