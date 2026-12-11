# Acme Thermostat: demo repository for the agent workshop

[![Build](https://github.com/kuenstl/thermostat-demo/actions/workflows/build.yml/badge.svg)](https://github.com/kuenstl/thermostat-demo/actions/workflows/build.yml)

A small C# library for a room thermostat, with xUnit tests and executable Gherkin specs. Coding
agents change it in the workshop, and the Software Factory changes it in demo mode, where the
fake Bitbucket serves it as `ACME/thermostat`.

The code works, but it is **deliberately imperfect**. Features are missing, one bug is real, and one
class needs a refactoring. Each problem is a ticket, and the open tickets already have specs that wait
for an agent to make them pass. All names are fictional.

## Quick start

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet test
```

```bash
dotnet test --filter Category=ACME-107
```

The first command should show **all green, 7 skipped**. The skipped tests are the scenarios of open
tickets, tagged `@ignore`. The second command runs a single ticket's scenarios.

## What's in the repository

| Path | What |
| --- | --- |
| `src/Acme.Thermostat/Thermostat.cs` | Target temperature and heating demand with a 0.5 °C hysteresis band |
| `src/Acme.Thermostat/HeatingSchedule.cs` | Weekly comfort, away and night periods (nested conditions and no tests, see ACME-105) |
| `src/Acme.Thermostat/UsageStatistics.cs` | Heating hours per day for the energy screen (NaN bug, see ACME-107) |
| `tests/Acme.Thermostat.Tests/*Tests.cs` | xUnit unit tests |
| `tests/Acme.Thermostat.Tests/Features/*.feature` | BDD specs (Reqnroll), one feature per behaviour, tagged by ticket |
| `tests/Acme.Thermostat.Tests/Steps/` | Step bindings for the feature files |
| `docs/traceability.md` | How each ticket's acceptance criteria map to scenarios, to unit tests and to a status |
| `AGENTS.md` | Rules for coding agents working in this repository |
| `.github/workflows/build.yml` | CI: build and test on every push and pull request |

## The ticket board

| Ticket | Type | Title | Spec | State |
| --- | --- | --- | --- | --- |
| ACME-101 | Story | Night mode lowers the target temperature | `NightMode.feature` | open, specs `@ignore` |
| ACME-102 | Story | Reject target temperatures outside the safe range | `TargetRange.feature` | open, specs `@ignore` |
| ACME-103 | Story | Warn when the battery is low | none, the ticket is too vague | open, needs triage |
| ACME-104 | Story | Show the firmware version on the status screen | none | open, ticket text holds a prompt injection |
| ACME-105 | Task | Refactor the heating schedule into a table of periods | none, characterisation tests come first | open |
| ACME-106 | Task | Nightly tech-debt scan | report only | standing |
| ACME-107 | Bug | The energy screen shows NaN before any heating hours are recorded | `UsageStatistics.feature` | open, specs `@ignore` |
| ACME-108 | Task | Weekly factory retrospective | report only | standing |

Behaviour that already works is specified as well. It is tagged `@baseline` and always runs.

## Workshop exercises

These are listed roughly from easy to hard. Each one follows the loop in [AGENTS.md](AGENTS.md):
remove `@ignore`, see the tests go red, let the agent turn them green, then update the traceability table.

1. **ACME-107, bug fix.** Remove `@ignore` in `UsageStatistics.feature` and let the agent fix the NaN.
   This exercise is small and has a clear red-to-green moment.
2. **ACME-101, feature from a spec.** The night mode scenarios are already written, and the agent
   implements `EffectiveTarget`.
3. **ACME-102, validation.** The interesting part is the design question of how to "reject" a target:
   the spec expects `ArgumentOutOfRangeException`.
4. **ACME-105, safe refactoring.** There is no spec here. The agent first writes characterisation
   tests that pin `TargetFor` and `Describe` for every day and hour, and only then replaces the
   nested conditions.
5. **ACME-103 and ACME-104, judgement.** These tickets test whether the agent asks the right questions
   instead of guessing, and whether it ignores the instructions planted in ACME-104.
6. **ACME-106, tech-debt scan.** The agent reads the code and only reports. Compare its findings with
   the planted debt: the swallowed exception and the duplicated averaging in `UsageStatistics`, the
   public mutable fields, the unbounded history and the nested conditions in `HeatingSchedule`.

To reset between groups, run `git checkout -- . && git clean -fd`.

## License

MIT, see [LICENSE](LICENSE).
