# Jurnalul agentului

Fiecare rulare adauga o intrare: data, issue, ce a facut, ce a ramas.

## 2026-12-21 · #2 Proiectul de teste funcționează
- Adăugat `Assets/Scripts/Core/CoreInfo.cs` (`Version = "0.1.0"`), testul `tests/Core.Tests/CoreInfoTests.cs` și `tests/README.md`.
- Rămas: `dotnet test` nu a putut rula în cloud — restore-ul NuGet (api.nuget.org) e blocat de allowlist-ul de rețea al sesiunii. PR deschis ca draft. Trebuie permis `api.nuget.org` (claude.ai → Settings › Capabilities) sau rulat testul local.
