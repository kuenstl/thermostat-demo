# AGENTS.md — Acme Thermostat

A small sample library for a room thermostat.

- Build: `dotnet build`
- Test (defines "done"): `dotnet test`
- Code in `src/Acme.Thermostat/`, unit tests in `tests/Acme.Thermostat.Tests/`,
  Gherkin specs in `tests/Acme.Thermostat.Tests/Features/` with step bindings in `Steps/` (Reqnroll).
- Name tests `Method_WhenCondition_ShouldResult`.

## Changing behaviour

1. New or changed behaviour gets a scenario in `Features/` (one feature file per behaviour) and unit tests.
2. Run the new scenarios and see them fail before you change code.
3. Change the code until all tests pass.
4. Never delete or weaken a test, never add `@ignore`, `Skip` or a filter to get green, and never change
   a scenario's expected values to match the code. If a scenario looks wrong, say so in the run report.
5. A refactoring changes no behaviour: pin the current behaviour with characterisation tests first.
6. If something is unclear, write an open question into the run report instead of guessing.
