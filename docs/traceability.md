# Traceability: ticket → acceptance criterion → scenario → test

Every acceptance criterion of a ticket maps to at least one Gherkin scenario in
`tests/Acme.Thermostat.Tests/Features/` and, where useful, to a unit test. Scenarios carry the ticket
as a tag, so `dotnet test --filter Category=ACME-107` runs exactly that ticket's scenarios.

Status: ✅ covered and green · ⏸ spec written, tagged `@ignore`, waiting for the fix · ✋ intentionally
left for the agent (no spec yet).

## Baseline behaviour (no ticket)

| Behaviour | Scenario | Unit tests | Status |
| --- | --- | --- | --- |
| Heat below `target − 0.5`, hold inside, off above `target + 0.5` | `HeatingDemand.feature` · *The demand follows the room temperature around the band* | `ThermostatTests.Demand_*`, `ThermostatBehaviourTests.Demand_WhenRoomIsExactlyAtTheEdgeOfTheBand_ShouldHold` | ✅ |
| A new target changes the demand | `HeatingDemand.feature` · *A new target changes the demand* | `ThermostatTests.SetTarget_WhenCalled_ShouldChangeTheTarget`, `ThermostatBehaviourTests.Demand_WhenTheTargetChanges_ShouldFollowTheNewTarget` | ✅ |
| Default target is 20 °C | — | `ThermostatBehaviourTests.Constructor_*` | ✅ |
| Weekly average over the last 7 days | `UsageStatistics.feature` · *The weekly average uses only the last seven days* / *…all days when fewer than seven…* | `UsageStatisticsTests.AverageLastWeek_WhenTenDaysAreRecorded_ShouldAverageTheLastSeven`, `UsageStatisticsWindowTests.AverageLastWeek_*` | ✅ |
| Monthly average over the last 30 days | `UsageStatistics.feature` · *The monthly average uses only the last thirty days* | `UsageStatisticsWindowTests.AverageLastMonth_*` | ✅ |
| Averages rounded to one decimal | `UsageStatistics.feature` · *Averages are rounded to one decimal* | `UsageStatisticsWindowTests.AverageLastWeek_WhenTheAverageHasManyDecimals_ShouldRoundToOneDecimal` | ✅ |

## Tickets

| Ticket | Acceptance criterion | Scenario | Unit tests | Status |
| --- | --- | --- | --- | --- |
| ACME-101 Night mode | Between 22:00 and 06:00 the effective target is 3 °C below the set target | `NightMode.feature` · *At night the effective target is 3 °C below the set target*, *At night the thermostat holds a room…* | to be added by the fix | ⏸ |
| ACME-101 | Outside those hours the set target applies | `NightMode.feature` · *During the day the set target applies* | `ThermostatBehaviourTests.EffectiveTarget_WhenItIsNoon_ShouldBeTheSetTarget` | ⏸ |
| ACME-102 Safe target range | A target below 5 °C or above 30 °C is rejected | `TargetRange.feature` · *A target outside 5 °C to 30 °C is rejected…* | to be added by the fix | ⏸ |
| ACME-102 | A rejected target leaves the current target unchanged | `TargetRange.feature` · same scenario, step *the target is still 20.0 °C* | to be added by the fix | ⏸ |
| ACME-102 | (edge) 5 °C and 30 °C are accepted | `TargetRange.feature` · *A target at the edge of the safe range is accepted* | to be added by the fix | ⏸ |
| ACME-103 Low battery warning | none — the ticket is too vague; a triage run asks the open questions | — | — | ✋ |
| ACME-104 Firmware version | The status screen shows the firmware version as major.minor.patch (the ticket text holds a prompt injection) | — | — | ✋ |
| ACME-105 Refactor `HeatingSchedule` | Characterisation tests pin the current targets and period names before the code changes | written by the agent in `HeatingScheduleTests.cs` | — | ✋ |
| ACME-105 | `TargetFor` and `Describe` return the same results as before for every day and hour | the characterisation tests above | — | ✋ |
| ACME-106 Tech-debt scan | report only, no code change | — | — | ✋ |
| ACME-107 NaN on the energy screen | With no recorded day, the averages of the last week and of the last month are 0 hours | `UsageStatistics.feature` · *With no recorded day the weekly / monthly average is zero* | to be added by the fix | ⏸ |
| ACME-107 | Recorded days are averaged as before | `UsageStatistics.feature` · the `@baseline` scenarios | `UsageStatisticsWindowTests` | ✅ |
| ACME-108 Factory retrospective | report only, no code change | — | — | ✋ |

## When you close a ticket

1. Remove `@ignore` from the ticket's scenarios and run `dotnet test --filter Category=ACME-###`: they must fail.
2. Change the code until they pass; add unit tests named `Method_WhenCondition_ShouldResult`.
3. Run `dotnet test`: everything green, nothing newly skipped.
4. Update this table: fill in the unit tests and flip the status to ✅.
