# Jurnalul agentului

Fiecare rulare adauga o intrare: data, issue, ce a facut, ce a ramas.

## 2026-12-22 – Issue #4 Fizica simplificată a trenului
- Făcut: `TrainInput`, `TrainConfig`, `TrainState`, `TrainSimulation.Step(input, dt)` în `Assets/Scripts/Core/Train/` + 6 teste NUnit.
- Panta vine prin `TrainInput.GradePercent` (o va furniza `TrackLayout`, issue #3).
- `dotnet test` oficial nu a rulat: api.nuget.org blocat în cloud. Testele au trecut (6/6) printr-un shim NUnit local, compilat cu C# 9.
- Rămas: rulare locală `dotnet test tests/Core.Tests`; deblocare NuGet în rețeaua sesiunilor; .meta pentru fișierele noi.
