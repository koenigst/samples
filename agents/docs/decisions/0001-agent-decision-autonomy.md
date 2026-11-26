# Agent Decision Autonomy

* Date: 2026-06-03

## Context and Problem Statement

Some agent decisions can have durable architectural or operational effects that are difficult to reverse.
Governance requires clear boundaries for autonomous decisions to protect the project from high-impact or unsafe changes.

## Decision Drivers

* Safety
* Risk containment
* Long-term impact
* Accountability

## Considered Options

* Full decision autonomy with human review
* Policy which decisions to defer to humans
* Defer all decisions to humans

## Decision Outcome

Chosen option: "Policy which decisions to defer to humans", because it preserves autonomy for routine work while ensuring consequential decisions are explicitly owned by humans.

### Consequences

* Good, because high-consequence decisions receive human oversight before execution.
* Bad, because agents might not apply the policy effectively.
* Bad, because some workflows may pause while awaiting human input.

## More Information

The policy is defined in [AGENTS.md](../../AGENTS.md) to make it accessible to agents.
