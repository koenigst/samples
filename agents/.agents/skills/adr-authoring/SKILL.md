---
name: adr-authoring
description: Write and supersede decision records. Use when recording a significant decision, creating or reviewing a decision record, or changing a previously recorded decision.
---

# ADR Authoring

Conventions are defined in `docs/decisions/README.md`.

## Workflow

1. Determine the next ID from the existing records.
2. Copy the template and fill it in.
3. Remove all template placeholders (`{...}`) and HTML comments (`<!-- ... -->`), and drop unused optional sections.
4. When superseding, reference the earlier record and state what changes.

## Verification

* The record follows the conventions and the template.
* No placeholders or comments remain.
* Links resolve.
