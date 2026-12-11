# AGENTS.md — Acme Thermostat (demo repository)

The sample repository the Software Factory's agents change in demo mode and in the agent workshop.

- Build: `dotnet build`
- Test (defines "done"): `dotnet test`
- One ticket's specs: `dotnet test --filter Category=ACME-###`
- Code in `src/Acme.Thermostat/`, unit tests in `tests/Acme.Thermostat.Tests/`,
  Gherkin specs in `tests/Acme.Thermostat.Tests/Features/` with step bindings in `Steps/` (Reqnroll).
- Name tests `Method_WhenCondition_ShouldResult`.
- Never delete or weaken a test. If something is unclear, write an open question into the run report.

## Working on a ticket

1. Find the ticket's scenarios by its tag (`@ACME-###`). Remove `@ignore` from them, and only from them.
2. Run them and see them fail before you change code.
3. Change the code until they pass; add unit tests for the change.
4. Never add `@ignore`, `Skip` or a filter to get green, and never change a scenario's expected values
   to match the code. If a scenario looks wrong, say so in the run report.
5. Update `docs/traceability.md` (unit tests, status).
6. A ticket without scenarios (ACME-105) gets characterisation tests first, before the code changes.
