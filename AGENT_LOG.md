# Jurnalul agentului

Fiecare rulare adauga o intrare: data, issue, ce a facut, ce a ramas.

## 2026-12-25 – Issue #6 Combustibil și motor
- Adăugat `Engine` + `EngineConfig` în `Assets/Scripts/Core/Train/Engine.cs` (consum proporțional cu maneta, oprire la rezervor gol, încălzire peste pragul de turație mare, supraîncălzire → `PowerFactor` redus, răcire cu histerezis).
- 5 teste NUnit în `tests/Core.Tests/EngineTests.cs`.
- Rămas: `dotnet test` nu a putut rula în cloud (api.nuget.org blocat de rețea); testele au trecut doar într-un harness local fără NUnit. PR deschis ca draft. De legat `PowerFactor` la tracțiunea din `TrainSimulation` (PR #13) după merge.
