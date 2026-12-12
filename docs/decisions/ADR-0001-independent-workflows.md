# ADR-0001: Keep workflows independently owned

- **Status:** accepted
- **Date:** 2026-12-11
- **Owners:** repository maintainers

## Context

The repository contains Blender asset generation, a Unity demo, sprite experiments and standalone utilities. They share art and some handoff files, but currently have different tools, outputs and verification needs. There is no root-level build contract or evidence that all workflows need the same runtime or release cadence.

## Decision

Keep each workflow's source, commands, dependencies and local verification with that workflow. Document cross-workflow assumptions at the asset handoff. Introduce shared packages or root automation only when repeated use establishes a stable contract.

## Consequences

Contributors can change or run one workflow without coordinating a repository-wide build. Cross-workflow handoffs need explicit file, rig, scale and import expectations. Some local setup may remain duplicated until reuse is demonstrated. Any future extraction should name its consumers and migration path.

## Alternatives considered

- We ruled out immediate consolidation because the current trees are separate production and exploration workflows with no shared executable boundary.
- We deferred a unified build because dependencies and checks are workflow-specific, and a root orchestrator would encode assumptions before they are stable.
