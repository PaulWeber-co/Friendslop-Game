# Teamorganisation

## Rollen (Vorschlag – an die Teamgröße anpassen, eine Person kann mehrere Rollen haben)
| Rolle | Aufgaben | Person |
|---|---|---|
| Product Owner / Game Director | Vision, Prioritäten im Backlog, entscheidet bei Design-Streit | Paul |
| Tech Lead / Netcode | Architektur, Netzwerk, Code-Reviews, Build | |
| Gameplay | Spielmechaniken (Beute, Wachen, Alarm) | |
| Art & Audio | Artstyle, Modelle/Assets, Sounds, Musik | |
| Level Design | Level-Layout, Szenen-Owner der Levels | |
| QA / Playtest-Organisation | Testabende, Bugs als Issues erfassen | alle |

## Prozess: Kanban mit 2-Wochen-Zielen („Sprint light“)
- **Backlog** = GitHub Issues, Board = GitHub Projects mit Spalten *Backlog → Diese Iteration → In Arbeit →
  Review → Fertig*.
- Issues klein schneiden (max. 1–2 Tage). Format: „Als Spieler möchte ich …, damit …“ + Akzeptanzkriterien.
- Labels: `gameplay`, `netcode`, `voice`, `art`, `audio`, `level`, `bug`, `tech-debt`, `ki-generiert`.
- Alle 2 Wochen: kurzer **Playtest-Abend** (alle spielen den aktuellen `main`-Stand) + 15-Min-Retro
  (Was lief gut? Was nervt? Was ändern wir?) → Ergebnis ins Projekttagebuch.
- Am Iterationsende Snapshot des Backlogs ablegen (siehe `docs/README.md`).

## Git-Workflow
Siehe Haupt-README Abschnitt 6. Kurzfassung:
`main` ist immer spielbar · Arbeit auf `feature/<issue-nr>-kurzname` · Pull Request mit „Closes #NR“ ·
mindestens ein Review · Meta-Dateien immer mitcommitten · Szenen nur durch den Szenen-Owner.

## Definition of Done
- [ ] Kompiliert ohne Fehler und neue Warnungen
- [ ] Mit Host + 1 Client getestet (Multiplayer Play Mode)
- [ ] Prefab statt Szenenänderung (oder Szenen-Owner hat zugestimmt)
- [ ] PR reviewt, Issue verlinkt
- [ ] Falls KI beteiligt: Eintrag in `docs/KI-Nutzung.md`, Label `ki-generiert`
- [ ] Bei Architekturentscheidung: ADR angelegt

## Kommunikation
- Kurzabstimmung im Discord/WhatsApp, **Entscheidungen** aber immer ins Repo (Issue-Kommentar oder ADR) –
  Chats sind später nicht auswertbar.
- Wöchentliches 15-Minuten-Sync (Was habe ich gemacht? Was mache ich? Wo hänge ich?).
