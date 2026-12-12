# Acme Thermostat

[![Build](https://github.com/kuenstl/thermostat-demo/actions/workflows/build.yml/badge.svg)](https://github.com/kuenstl/thermostat-demo/actions/workflows/build.yml)

A small C# library for a room thermostat, with xUnit tests and executable Gherkin specs (Reqnroll).
It is a sample repository for coding agents: small enough to read in a few minutes, with room for
new features, one real bug and a class that needs a refactoring. All names are fictional.

## Quick start

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet test
```

All tests pass and none are skipped.

## What's in the repository

| Path | What |
| --- | --- |
| `src/Acme.Thermostat/Thermostat.cs` | Target temperature and heating demand with a 0.5 °C hysteresis band; Boost raises the target by 2 °C for 30 minutes, until a target is set |
| `src/Acme.Thermostat/HeatingSchedule.cs` | Weekly comfort, away and night periods |
| `src/Acme.Thermostat/UsageStatistics.cs` | Heating hours per day for the energy screen |
| `tests/Acme.Thermostat.Tests/*Tests.cs` | xUnit unit tests |
| `tests/Acme.Thermostat.Tests/Features/*.feature` | Gherkin specs of the current behaviour, one feature per behaviour |
| `tests/Acme.Thermostat.Tests/Steps/` | Step bindings for the feature files |
| `AGENTS.md` | Rules for coding agents working in this repository |
| `.github/workflows/build.yml` | CI: build and test on every push and pull request |

## License

MIT, see [LICENSE](LICENSE).
