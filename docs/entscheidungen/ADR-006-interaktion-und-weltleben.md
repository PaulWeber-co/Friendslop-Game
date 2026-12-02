# ADR-006: Interaktion (E) server-autoritativ, Welt-Animationen deterministisch über die Server-Zeit
30.11.2026 · angenommen · Paul, Claude

## Kontext
Spieler sollen per **E** mit der Welt interagieren (Türen, ATM, Kassen, Safes, Vitrinen, Beute, Lichtschalter,
Fernseher, Alarm). Gleichzeitig soll die Welt lebendig wirken (Verkehr, Ampeln, Vögel, Uhren) – bei bis zu
8 Spielern (4 gegen 4), ohne das Netzwerk zu fluten.

## Optionen
- **A: Jede Interaktion lokal ausführen und per RPC an alle verteilen** – schnell gebaut, aber jeder Client kann
  schummeln, Zustände laufen bei Lag/Spät-Joinern auseinander.
- **B: Server-autoritativ** – Client fragt per `[Rpc(SendTo.Server)]` an, Server prüft (Abstand, Verfügbarkeit)
  und setzt `NetworkVariable`s; alle Clients stellen nur dar. Spät-Joiner bekommen automatisch den Zustand.
- Für Deko-Bewegung: **NetworkTransform pro Auto/Vogel** (teuer, viel Traffic) vs. **deterministisch aus der
  Server-Zeit berechnen** (`NetworkManager.ServerTime`) – null Traffic, alle sehen dasselbe.

## Entscheidung
- **B** für alles Spielrelevante: Basisklasse `Interactable` (Prompt, Haltezeit, Lärm), Unterklassen
  `InteractableDoor`, `LootItem`, `LootContainer`, `AtmMachine`, `DeviceToggle`, `AlarmButton` (+ `AlarmSystem`).
  `PlayerInteractor` (nur Owner) zielt per SphereCast, zählt die Haltezeit, schickt die Anfrage.
  Beute wird nicht despawnt, sondern per `NetworkVariable<bool>` ausgeblendet → funktioniert für Szenenobjekte.
- **Deterministisch** für reine Optik: `WorldClock` (Server-Zeit), `TrafficCycle`/`TrafficSignal` (Ampelphasen),
  `TrafficCar` (Autos queren nur bei Grün), `BirdFlock`, `ClockHands`.
- Bank-Eingang bleibt `AutoDoor` (lokal, aber deterministisch, weil Spielerpositionen synchron sind).

## Folgen
- Neue Interaktionen = neue Unterklasse von `Interactable`, kein Netzwerkcode nötig außer `NetworkVariable`s.
- Haltezeit wird client-seitig gezählt (Server prüft nur Abstand) – reicht unter Freunden; bei Bedarf später
  serverseitig validieren (Start-/Ende-RPC).
- Fahrende Autos haben keine Kollision (sie würden sonst Spieler "durchfahren"). Später: Autos halten vor
  Spielern an → braucht Server-Logik.
- Team-Rechte (nur Wachen dürfen Alarm zurücksetzen, nur Räuber knacken) kommen mit dem Team-System.
