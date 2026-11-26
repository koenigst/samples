# Agent Tools

This file describes the basic conventions when working with agent tools in this workspace.
It is written by humans and should provide guidelines to agent tools.

## Agent Skills

* Agent tools use skills for knowledge persistence and aggregation.

* Skills use the [agentskills.io](https://agentskills.io/specification) format.

* The skills are stored in the tool agnostic location of `.agents/skills/` relative to the repository root.

* It is the agent tool's responsibility to keep the skills up-to-date and correct.
It should create or update skills when significant knowledge is gained.

## Working Files

* Agent tools must put all temporary files under `.agents/temp/` relative to the repository root.

* Agent tools must use a git worktree under `.agents/temp/` for non-trivial changes.

## Decision Making

* Agent tools must aggregate grounded information before evaluating the considered options.

* Agent tools must defer the decision to humans if the decision meets at least one of the following criteria.

  * The outcome of the decision has a large impact on future decisions.

  * The outcome of the decision carries a significant risk.

  * Insufficient information is available to make the decision.

* When deferring decisions to humans, all considered options should be presented together with the relevant information.

* Multiple decisions should be presented in chunks of 2-5 decisions instead of prompting for each decision individually.

## Documentation

These rules apply to all documentation, including agent files.

* Every concept, rule, and detail has exactly one source of truth.
Other files refer to it by name instead of restating it.

* Content is frugal: include only what the reader would not know or do correctly without it.
Language and grammar remain proper.

* Link between files only when the target is not obvious from context.

* Sources of truth rank from strongest to weakest:

  1. Decision records in `docs/decisions/`.
  2. Specifications: e.g. requirements, interface documentation, and architecture documents.
  3. `AGENTS.md`.
  4. Other documentation.
  5. Skills.

* A weaker source must not contradict or restate a stronger one.
When a conflict is found, fix the weaker source.
Defer to humans instead if the weaker source should not be changed or the stronger source appears wrong.
