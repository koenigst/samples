---
name: decision-making
description: Evaluate options with grounded evidence, decide safely, and defer to humans when required. Use when a task has multiple valid options, a choice affects architecture, workflow, cost, reliability, or security, or trade-offs need explicit comparison.
---

# Decision Making

Applies the decision-making policy in `AGENTS.md`.

## Workflow

1. Define the decision scope in one sentence.
2. Identify weighted decision drivers, e.g. correctness, risk, reversibility, effort, and maintainability.
3. Evaluate each considered option against the drivers, including risks and confidence.
4. If a defer criterion applies, defer using the format below.
Otherwise, state the selected option and why the alternatives were rejected.
5. Record significant decisions with `adr-authoring`.

## Defer-to-Human Format

* Decision needed: one-sentence scope.
* Why defer: the applicable defer criteria.
* Options: pros, cons, and key risks of each.
* Recommendation: best current option and the evidence still missing.
