# Protokoll der KI-Nutzung

Grundlage für das KI-Verzeichnis der Hausarbeit. Eine Zeile pro nennenswertem Einsatz.
**Menschliche Prüfung** = Wer hat das Ergebnis wie kontrolliert (Review, Compile, Playtest, nur gelesen …)?

| Datum | Person | Werkzeug | Zweck / Auftrag (kurz) | Ergebnis | Menschliche Prüfung |
|---|---|---|---|---|---|
| 30.11.2026 | Paul | Claude (Claude-Projekt, Sprachnachricht) | „Alles einrichten, Grundstein legen, erklären“ | Projekt-Assistent zerlegt Auftrag in 8 Schritte und startet Claude Code auf dem Mac | Paul liest Statusberichte |
| 30.11.2026 | Paul | Claude Code (Opus, ferngesteuert) | Tools prüfen/installieren (git-lfs, Unity Hub), Unity-LTS ermitteln | installiert bzw. ermittelt (6000.3.29f1) | Paul bestätigt Version im Hub (Screenshot) |
| 30.11.2026 | Paul | Claude Code | Unity-Projekt + Pakete + Settings anlegen | `Packages/manifest.json`, ProjectSettings | ausstehend: erstes Öffnen im Editor |
| 30.11.2026 | Paul | Claude Code | Grundgerüst-Code (Netcode, FPS-Controller, Vivox-Voice, Chat, Noise-Hook, Editor-Setup) | 11 C#-Dateien | KI prüft APIs gegen Paket-Quelltexte; Batch-Compile: 0 Fehler beim ersten Versuch; Playtest ausstehend |
| 30.11.2026 | Paul | Claude Code | Git/LFS/Smart-Merge, README, CLAUDE.md, Push zu GitHub | Repo online | Paul entscheidet: Repo bleibt öffentlich |
| 30.11.2026 | Paul | Claude Code + Unity-Skill `setup-vivox-voice-chat` | Abgleich des Voice-Codes mit offizieller Unity-Anleitung | Fehler gefunden (Join-Semantik) und behoben | Diff im Commit nachvollziehbar |
| 30.11.2026 | Paul | Claude Code | Doku-Struktur, ADRs, Überblick Spieleentwicklung | `docs/` | Paul liest |
| 30.11.2026 | Paul | Claude Code + MCP for Unity (Editor live) | Konsolenfehler „duplicate GlobalObjectIdHash“ (Player) beheben | Default-Prefab-Liste abgeschaltet/gelöscht, `ProjectSetup.cs` angepasst; Play-Test Host (LAN): 0 Fehler | Paul hat vorher Relay/Vivox am Bildschirm getestet; Diff im Commit |
| 30.11.2026 | Paul | Claude Code + MCP for Unity (Editor live) | Look-Mockup: Straßenkreuzung mit begehbarer Bank (Schalter, Tresor, Türen), Licht, Post-Processing | Kenney-Kits (CC0) importiert, `BankMockupBuilder.cs` erzeugt Szene `Bank_Kreuzung` + Prefabs; `AutoDoor`; Bugfix eigener Visor vor der Kamera; Play-Test Host: 0 Fehler | Paul begutachtet Szene im Editor (Wegwerf-Mockup) |
| 30.11.2026 | Paul | Claude Code + MCP for Unity (Editor live) | Mockup ausbauen: Proportionen, 5 begehbare eingerichtete Gebäude, Interaktion per E, lebendige Welt, Lighting, Texturen | Interaktionssystem (7 Klassen), Ambient-Skripte, Builder in `Editor/Mockup/`, CC0-Texturen (ambientCG), OFL-Fonts, TMP; Bugs selbst gefunden (Mesh-Wicklung, Reflection Probes); Play-Test: 10 Interaktionen über Server ok, 0 Fehler, ~126 fps im Editor | Paul begutachtet im Editor; Mehrspieler-Test steht aus |
| 30.11.2026 | Paul | Claude Code + MCP for Unity (Editor live) | Fehler fixen (Türen, Proportionen, Anordnung), bessere Autos, Minispiele (Among-Us-Stil), Lotto, mehrere Einbruchswege, Spielspaß | 10 Minispiele, Lotto/Rubbellos (server-entschieden), Leitern, Bankstrom + Live-Kameras, Keller/Kanalisation/Dach/Schacht/Waschsalon-Routen, prozedurale Autos; Draufsicht-Audit aller Räume; Play-Test: 0 Fehler | Paul spielt Routen + Minispiele selbst durch; Mehrspieler-Test offen |
| 02.12.2026 | Paul | Claude (Claude-Projekt, Cloud + GitHub-API) | Repo als ersten Prototypen an die Gruppe geben: offene PRs aufräumen, README für Neue, Screenshots, Kurzbeschreibung | Gestapelte PRs #3 → #5 → #7 nacheinander nach `main` gemergt (Merge-Commits), PR #1 als überholt geschlossen; README um Abschnitt „Für Neue“ ergänzt, Spielbeschreibung auf Räuber vs. Wachen aktualisiert | Paul prüft README und Screenshots, bevor er das Repo weitergibt |
| 10.12.2026 | Paul | Hermes Agent (lokal, Qwen3.6-35B) | Sound (AudioManager + 293 Kenney-Clips), Vivox-Voice, Team-System, Rundenleitung mit Gewinnbedingungen; VivoxService-Compile-Fix | 4 Features auf Branch `feature/9-sound-teams-ki-wachen`; Editor eingefroren → Verifikation per Standalone-Roslyn-Check (0 Fehler); Playtest ausstehend | Paul startet Editor neu und spielt den Playtest; Diffs in den Commits nachvollziehbar |
| 10.12.2026 | Paul | Hermes Agent (lokal, Qwen3.6-35B) | KI-Wachen: server-authoritative NPC-Wachen (Patrouille, Geräusch-Untersuchung, Sicht-Verfolgung, Fangen → Alarm + Teleport), Laufzeit-Spawner ohne Scene-Wiring | `AiGuard` + `AiGuardDirector` + `PlayerController.All`-Registry; Standalone-Compile-Check: 0 Fehler | Playtest ausstehend (Editor eingefroren); KI-Logik bewusst einfach gehalten, Balancing (Sichtweite, Cooldowns) per Inspector |
| 10.12.2026 | Paul | Claude Code | Unity-Hang beim Asset-Import diagnostizieren und beheben; Code-Quality-Review der 8 Commits vom 10.12. | Ursache: schreibgeschützte Ordnerrechte (Zip von 2017) im Kenney-Audio-Pack → `chmod -R u+w` + Library-Rebuild; Batchmode-Test grün; fehlende `.meta`-Dateien nachcommittet | Paul öffnet Editor und macht Playtest; Review-Befunde (fehlender Compile-Check vor Commits) in seiner Hand |

## Beobachtungen (für die Auswertung)
- KI arbeitet sehr schnell bei Boilerplate (Projektstruktur, Konfiguration, Standard-Code).
- Grenzen: Ohne installierten Editor kein Compile-Test → KI musste Korrektheit indirekt absichern
  (Abgleich mit Paket-Quelltexten). Sicherheitsregeln verhindern das Ausführen fremder Installationsskripte
  → Mensch übernimmt diese Schritte.
- Zweite Quelle (offizielle Unity-Skills) hat einen Fehler im KI-Code aufgedeckt → Empfehlung: KI-Ergebnisse
  immer gegen offizielle Doku/Beispiele prüfen lassen.
- Mensch-in-der-Schleife bei: Logins, Lizenz, Versionswahl, Sichtbarkeit des Repos, Löschen von Dateien.