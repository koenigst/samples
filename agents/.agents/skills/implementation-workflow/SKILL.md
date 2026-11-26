---
name: implementation-workflow
description: Implement features, fixes, and refactorings end-to-end, from understanding and planning through implementation, validation, review, and handover. Use when implementing or changing code, documentation, tooling, or agent assets beyond a trivial edit.
---

# Implementation Workflow

## Workflow

1. Explore affected code, tests, docs, decision records, and integration points.
2. For big changes (new component, cross-cutting concern, or breaking change), draft a plan with scope, affected files, interfaces, and risks, and get user approval before implementing.
3. Resolve open choices with `decision-making`.
4. Design the interface and placement (location, naming, layer) before filling in details.
5. Implement in small steps without unrelated changes; write a failing test before production code where tests exist.
6. Build, test, and lint after each step; a step is not done until all pass.
7. Update documentation and agent assets affected by the change.
8. Review the changes with `review-changes`, preferably in a subagent; return to step 1 with significant findings.
9. Capture reusable knowledge with `knowledge-capture`.
10. Report a summary of the changes, skill updates, remaining risks, and follow-up work.

## Verification

* Tests for new behavior fail when that behavior is removed or broken.
