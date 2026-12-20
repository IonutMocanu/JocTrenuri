# Backlog – Faza 1 (prototip single-player)

Fiecare punct devine un GitHub Issue cu eticheta `agent-ready`. Ordinea contează.
„Editor” = ce legi tu manual în Unity după merge.

## 1. Proiectul de teste funcționează
Creează `Assets/Scripts/Core/CoreInfo.cs` (o clasă cu `Version = "0.1.0"`) și un test care o verifică.
- [ ] `dotnet test tests/Core.Tests` trece
- [ ] README scurt în `tests/` cu comanda

## 2. Linia de cale ferată ca date
`TrackLayout`: o listă de segmente (lungime în metri, limită de viteză în km/h, tip: drept/curbă, pantă în %).
Încărcare din JSON (`Assets/Data/Tracks/test_line.json`, ~3 km, 2 curbe, o pantă).
- [ ] Teste: lungime totală, găsirea segmentului la o distanță dată, JSON invalid dă eroare clară

## 3. Fizica simplificată a trenului
`TrainState` + `TrainSimulation.Step(input, dt)`: accelerație din manetă (0–1), frână (0–1), frecare,
pantă. Viteză și poziție pe linie (distanță parcursă).
- [ ] Teste: accelerează de la 0, frâna oprește trenul, panta în sus încetinește, viteza nu devine negativă

## 4. Regula de deraiere
Dacă viteza depășește limita segmentului cu peste 15% timp de peste 3 s → `Derailed`, cu eveniment.
Sub 15% doar avertisment (`OverspeedWarning`).
- [ ] Teste pentru prag, durată, resetarea cronometrului când încetinești

## 5. Combustibil și motor
Consum proporțional cu maneta; la 0 motorul se oprește. Temperatură motor care crește la turație mare;
supraîncălzire → putere redusă.
- [ ] Teste pentru consum, oprire, supraîncălzire și răcire

## 6. Gări și oprire în stație
`Station` (poziție pe linie, nume, ora de plecare). Trenul e „oprit în stație” dacă viteza < 1 km/h
în intervalul ±20 m de peron. Evenimente `ArrivedAtStation` / `DepartedStation`.
- [ ] Teste: oprire corectă, depășirea peronului, plecare

## 7. Sistemul de incidente (data-driven)
`IncidentDefinition` din JSON (id, condiții de declanșare, probabilitate, efecte) + `IncidentDirector`
care le declanșează pe parcurs cu seed (determinist). Primele 2 incidente: „vacă pe linie” (trebuie să
frânezi până la X m) și „frâne defecte” (frâna la 50% timp de 30 s).
- [ ] Teste deterministe cu seed fix

## 8. Pasageri și bilete
`Passenger` (destinație, are bilet sau nu, stare de spirit). Urcă/coboară în gări. Venit din bilete.
Pasagerii nemulțumiți (întârzieri, frâne bruște) scad starea de spirit.
- [ ] Teste: urcare/coborâre, venit, scăderea stării de spirit

## 9. Incidentul „pasager agresiv”
Un pasager cu starea de spirit sub prag devine agresiv; conductorul trebuie să-l „rezolve” (acțiune) în
60 s, altfel alți pasageri din vagon scad în stare de spirit.
- [ ] Teste pentru declanșare, rezolvare, consecințe

## 10. Sumarul cursei
`RunSummary`: distanță, întârziere totală, venit, incidente rezolvate/ratate, deraieri, scor final.
- [ ] Teste pentru calculul scorului
- Editor: ecran simplu de final de cursă
