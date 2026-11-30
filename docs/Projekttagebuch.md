# Projekttagebuch

Format pro Eintrag: **Datum · Wer · Was** → Probleme → Lösung/Entscheidung → offene Punkte.
Neue Einträge oben anfügen.

---

## 30.11.2026 · Paul + Claude (Claude Code, ferngesteuert über Claude-Projekt) · Projektstart / Setup

**Ziel:** Entwicklungsumgebung auf Pauls MacBook (Apple Silicon) einrichten und ein spielbares Grundgerüst
für einen Koop-Heist mit Proximity-Voice anlegen („Test/Mockup“ als Ausgangspunkt).

**Ablauf**
1. 09:15 Paul beauftragt Claude per Sprachnachricht im Claude-Projekt: „alles einrichten, Grundstein legen,
   alles erklären“. Der Projekt-Assistent formuliert daraus einen strukturierten Auftrag (8 Schritte) und
   startet eine Claude-Code-Sitzung direkt auf dem Mac.
2. Bestandsaufnahme: Homebrew, git, gh (eingeloggt), uv, Python, Node, Claude Code vorhanden;
   fehlend: git-lfs, Unity Hub, Unity Editor.
3. git-lfs und Unity Hub 4.0.2 per Homebrew installiert.
4. Neueste Unity-6-LTS über die Unity-Release-API ermittelt: **6000.3.29f1** (19.11.2026).
5. Projekt `~/Programs/FriendslopGame` von Hand angelegt (manifest.json, ProjectSettings), weil noch kein
   lizenzierter Editor da war. Paketversionen aus der Unity-Registry gezogen.
6. Grundgerüst-Code geschrieben (Netzwerk, Spieler, Voice, Chat, Noise-Hook, Editor-Setup-Skript).
   Da kein Compiler verfügbar war, wurden alle verwendeten APIs gegen die Quelltexte bzw. `.api`-Dateien
   der exakten Paketversionen geprüft.
7. Git: Repo initialisiert, Unity-.gitignore, `.gitattributes` (LFS + Smart Merge), erster Commit.
8. Paul legt das GitHub-Repo `PaulWeber-co/Friendslop-Game` an (öffentlich) → Claude pusht dorthin.
9. Paul installiert Unity 6000.3.29f1 + Windows Build Support (Mono) selbst über Hub/Unity CLI.
10. Offizielle Unity-Agent-Skills (37 Stück, u. a. `setup-vivox-voice-chat`, `build-multiplayer-game`)
    projektlokal für Claude Code installiert (`.claude/skills`).
11. Dokumentationsstruktur (`docs/`) angelegt – Grundlage für die Hausarbeit.
12. Erster Import im Batchmode (`Tools/unity-batch.sh setup`): alle Pakete inkl. MCP for Unity aufgelöst,
    **0 Compile-Fehler**, Szene `Main`, Player-Prefab, URP-Asset und NetworkPrefabs erzeugt. Zweiter
    Compile-Lauf nach Umstellung auf Input System „Both“: ebenfalls fehlerfrei (≈ 40 s).
13. Speicher aufgeräumt: abgebrochene Downloads (Hub), Installer, Homebrew-Cache.

**Probleme & Lösungen**

| # | Problem | Ursache | Lösung |
|---|---|---|---|
| P1 | Unity Hub lässt sich nicht mehr per Kommandozeile steuern („`editors` is not supported by the native Unity Hub“) | Unity Hub 4 hat die Headless-Befehle entfernt, Ersatz ist die separate „Unity CLI“ | Unity-CLI-Installationsskript heruntergeladen und geprüft |
| P2 | Claude durfte das Unity-CLI-Installationsskript nicht ausführen | Sicherheitsregel der KI-Umgebung (heruntergeladenes Skript, ändert Shell-Konfiguration) | Installation als „Handgriff“ an Paul übergeben → Paul installiert selbst. *Beobachtung: Mensch bleibt bei sicherheitsrelevanten Schritten in der Schleife.* |
| P3 | Bildschirmsteuerung durch Claude kam nicht zustande | Freigabe-Dialog lief ab, weil Paul nicht am Rechner war | Anleitung per Chat statt Fernsteuerung |
| P4 | Hub lud zusätzlich Unity 6000.6.11f1 + WebGL-Modul + Doku (≈ 6 GB) | Falsche Version/Module im Hub angeklickt | Download abgebrochen, Reste entfernt; Hinweis im README, welche Version die richtige ist |
| P5 | Unsicherheit, welcher Download (Silicon/Intel) | Hub zeigt beide Architekturen | Silicon (Apple M-Chip) |
| P6 | Vivox-Code setzte „verbunden“ zu früh | `Join…ChannelAsync` ist fertig, wenn die *Anfrage* raus ist, nicht wenn man im Kanal ist (aus Unitys offiziellem Vivox-Skill) | Umgestellt auf `ChannelJoined`/`ChannelLeft`-Events. *Beispiel dafür, wie KI-generierter Code durch eine zweite, dokumentationsgestützte Quelle korrigiert wurde.* |
| P7 | GitHub-Repo ist öffentlich, ursprünglich war privat geplant | Paul hat es öffentlich angelegt | Entscheidung Paul: bleibt vorerst öffentlich |

**Entscheidungen** (Details in `entscheidungen/`): Engine Unity 6 LTS (ADR-001), Netcode for GameObjects +
Relay (ADR-002), Vivox für Voice/Chat (ADR-003), GitHub + LFS statt Unity Version Control (ADR-004),
Claude via MCP for Unity + Unity-Skills (ADR-005).

**Offen**
- [x] Basis-Szene erzeugt, Compile-Check fehlerfrei
- [ ] Projekt im Editor öffnen, Play → Host (LAN) testen; zu zweit über Multiplayer Play Mode
- [ ] Unity Cloud: Projekt-ID verknüpfen, Relay/Lobby/Vivox aktivieren
- [ ] MCP for Unity im Editor starten und mit Claude Code testen
- [ ] Team-Mitglieder ins Repo einladen, GitHub-Projects-Board anlegen
- [ ] Game-Design: Kernschleife, Setting, Artstyle festlegen

## 30.11.2026 · Paul + Claude (Claude Code über MCP for Unity) · Erster Editor-Test, Prefab-Fehler behoben

**Bildschirm-Tests (Paul, im Editor)**
- Unity Cloud ist verknüpft. Play → Host (Relay): **Join-Code wird erzeugt**, UGS-Login klappt,
  **Vivox Positional- und Text-Kanal beigetreten**. Relay und Vivox funktionieren also grundsätzlich.
- MCP for Unity läuft; Claude Code steuert den offenen Editor (Szene, Assets, Play Mode, Konsole) direkt.

**Probleme & Lösungen**

| # | Problem | Ursache | Lösung |
|---|---|---|---|
| P8 | Konsole: „NetworkPrefab (Player) has a duplicate GlobalObjectIdHash source entry value of: 4223943082“ und Warnung „[Netcode] Removing invalid prefabs from Network Prefab registration (SourceHash: 0, TargetHash: 0)“ | Netcode for GameObjects erzeugt standardmäßig `Assets/DefaultNetworkPrefabs.asset` und hängt sie an jeden neu angelegten NetworkManager. Unser Setup-Skript hat zusätzlich die eigene `Settings/NetworkPrefabs.asset` eingetragen → Player war doppelt registriert. Die Warnung ist eine Folge davon: NGO verwirft den doppelten Eintrag. | Project Settings → Netcode for GameObjects → „Generate Default Network Prefabs“ aus (`ProjectSettings/NetcodeForGameObjects.asset`), DefaultNetworkPrefabs aus dem NetworkManager in `Main.unity` entfernt und das Asset gelöscht. `ProjectSetup.cs` schaltet das Setting jetzt selbst ab, löscht die Default-Liste und lässt im NetworkManager nur unsere Liste zu – ein erneutes „Friendslop/Setup Basis-Szene“ erzeugt den Fehler nicht wieder. Konvention (CLAUDE.md): nur `Assets/_Project/Settings/NetworkPrefabs.asset`. |

**Test nach dem Fix** (über MCP: Konsole geleert, Play, „Host (LAN)“ ausgelöst, Konsole gelesen, Stop):
Host läuft, 1 Client verbunden, Player gespawnt, 1 registriertes Netzwerk-Prefab, Vivox-Kanäle beigetreten.
**0 Fehler.** Übrig sind 2 harmlose Warnungen: MCP-for-Unity-WebSocket beim Wechsel in den Play Mode und
„[Voice] Verlassen: Vivox SDK was uninitialized…“ beim Stoppen (Reihenfolge beim Herunterfahren).

**Offen**
- [x] Projekt im Editor öffnen, Play → Host (LAN) testen
- [x] Unity Cloud verknüpfen, Relay/Vivox getestet
- [x] MCP for Unity mit Claude Code testen
- [ ] Zu zweit über Multiplayer Play Mode testen (Join per Code)
- [ ] Vivox-Warnung beim Stoppen aufräumen (Leave vor Uninitialize)
