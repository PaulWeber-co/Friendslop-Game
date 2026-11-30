# ADR-001: Engine – Unity 6 LTS (6000.3.29f1)
30.11.2026 · angenommen · Paul, Claude

## Kontext
Kleines Team (1–4 Personen), Koop-Multiplayer in 3D, Proximity-Voice, schnelle Prototypen, Mac + Windows.
Erfahrung im Team gering, KI-Unterstützung soll stark genutzt werden.

## Optionen
- **Unity 6** – C#, riesige Community, viele Tutorials/Assets; die meisten „Friendslop“-Koop-Hits sind
  Unity-Spiele; Netcode, Relay und Vivox aus einer Hand; MCP for Unity für Claude.
- **Godot 4** – kostenlos, Open Source, leichtgewichtig, GDScript/C#; Multiplayer-API ok, aber kaum fertige
  Voice-/Relay-Dienste, kleinere Asset-Auswahl.
- **Unreal Engine 5** – Top-Grafik, starkes Replikationssystem, aber schwer (C++/Blueprints), große
  Projekte, langsame Iteration auf dem Mac; 5 % Umsatzbeteiligung ab 1 Mio. USD.

## Entscheidung
Unity 6, und zwar die **LTS**-Linie (Long Term Support, 2 Jahre Bugfixes, keine Experimente).
6000.6/6000.7 (Tech/Beta) bewusst nicht – Paketkompatibilität und Stabilität sind wichtiger.

## Folgen
- Alle im Team müssen exakt dieselbe Editor-Version nutzen (steht in `ProjectSettings/ProjectVersion.txt`).
- Update auf eine neuere LTS nur bewusst, auf eigenem Branch, mit Test.
