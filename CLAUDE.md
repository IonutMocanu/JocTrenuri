# JocTrenuri (nume de lucru: Ultima Cursă)

Joc 3D co-op (1–4 jucători) în Unity 6 LTS + URP. Echipa conduce un tren de pasageri printr-o lume
est-europeană ploioasă (România anilor '80–'90), rezolvă incidente pe drum și explorează orașele din gări.
Planul complet e în doc-ul „Plan de dezvoltare – joc co-op cu tren”.

## Arhitectură (important pentru agenți)

- `Assets/Scripts/Core/` – **logica pură a jocului**, C# simplu, FĂRĂ `UnityEngine` (asmdef `TrenCore`,
  `noEngineReferences: true`). Viteză, deraiere, incidente, pasageri, quest-uri, economie.
  Aici lucrează agenții.
- `Assets/Scripts/Game/` – MonoBehaviour-uri subțiri care leagă Core de scene, input și rețea.
  Le face dezvoltatorul în Editor; agenții le ating doar dacă issue-ul cere explicit.
- `Assets/Data/` – conținut data-driven (JSON/ScriptableObjects): incidente, quest-uri, dialoguri.
- `tests/Core.Tests/` – teste NUnit care compilează `Assets/Scripts/Core/**` în afara Unity.
- Multiplayer: Netcode for GameObjects + Unity Multiplayer Services (sessions + Relay). Gazda e autoritară:
  logica din Core rulează pe gazdă, clienții primesc starea.

## Comenzi

```bash
dotnet test tests/Core.Tests        # rulează înainte de orice PR
```

Dacă `dotnet` lipsește: `apt-get install -y dotnet-sdk-8.0` (sau scriptul oficial dotnet-install).
Editorul Unity NU e disponibil în cloud: nu încerca să-l instalezi sau să-l pornești.

## Reguli de cod

- C# 9 compatibil cu Unity: fără `record struct`, fără funcționalități .NET peste ce suportă Unity 6.
- Fără `UnityEngine` în Core. Pentru vectori/timp folosește tipuri proprii sau `System.Numerics`.
- Logica e deterministă și primește `deltaTime` ca parametru (ușor de testat, ușor de sincronizat).
- Nume de clase/metode în engleză; textele pentru jucători în fișiere de date (RO + EN).
- Fiecare comportament nou vine cu cel puțin un test.

## Fluxul agentului (rulare nesupravegheată)

1. Ia **un singur** issue: cel mai vechi deschis cu eticheta `agent-ready` care nu are deja un PR.
2. Creează branch-ul `agent/<nr-issue>-<descriere-scurta>`. Nu lucra niciodată direct pe `main`.
3. Implementează strict ce cer criteriile de acceptare. Nimic în plus.
4. Rulează `dotnet test tests/Core.Tests`. Dacă după 3 încercări testele nu trec, oprește-te:
   deschide PR ca draft și explică blocajul.
5. Deschide un Pull Request cu „Closes #<nr>”, un rezumat scurt și ce trebuie legat în Editor.
6. Adaugă o intrare în `AGENT_LOG.md` (data, issue, ce ai făcut, ce a rămas).
7. **Nu da niciodată merge.** Nu modifica scene (`.unity`), prefab-uri, `ProjectSettings/` sau `Packages/`
   decât dacă issue-ul cere explicit.
8. Fii econom: citește doar fișierele necesare, nu rescrie fișiere întregi pentru schimbări mici.
