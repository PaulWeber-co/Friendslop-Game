# Projekttagebuch

Neueste Einträge oben. Pro Eintrag: **Was** wurde gemacht, **welches Problem** gab es, **wie** wurde es
gelöst, **was lernen wir daraus**. Lieber kurz und regelmäßig als lang und selten.

---

## 2026-11-30 – Technisches Grundgerüst (Mockup) auf Pauls MacBook

**Ziel:** Eine Entwicklungsumgebung und ein lauffähiges Grundgerüst, auf dem das Team aufbauen kann.
Ausdrücklich ein Test/Mockup, noch keine finale Spielentscheidung.

**Vorgehen:** Paul hat die Einrichtung an Claude (KI-Assistent) delegiert. Claude hat über eine
Fernsteuerungs-Sitzung im Terminal des Macs gearbeitet; Schritte mit Login, Lizenz und Passwort hat Paul
selbst gemacht.

**Ergebnis:**
- Werkzeuge: Homebrew, git, Git LFS, GitHub CLI, uv, Unity Hub 4, Unity 6000.3.29f1 (Unity 6.3 LTS) mit
  Windows Build Support (Mono).
- Unity-Projekt `FriendslopGame` mit Netcode for GameObjects, Unity Relay/Sessions, Vivox
  (Proximity-Voice + Textchat), Input System, Multiplayer Play Mode und MCP for Unity (KI-Anbindung).
- Code-Grundgerüst: Host/Join-Menü (LAN + Join-Code), First-Person-Spieler, Voice, Chat,
  Geräusch-Schnittstelle für spätere KI-Wachen, Editor-Menü zum Erzeugen der Testszene.
- GitHub-Repo mit Git LFS, Unity-`.gitignore`, Smart Merge, README und `CLAUDE.md`.

**Probleme und Lösungen:**

| Problem | Ursache | Lösung | Lehre |
|---|---|---|---|
| Unity-Editor ließ sich nicht per Kommandozeile installieren | Unity Hub 4 hat die alte Headless-Installation entfernt | Installation über den Hub-Link `unityhub://6000.3.29f1/…` bzw. die neue `unity`-CLI | Tool-Doku ändert sich schnell; Versionen festhalten |
| Projekt konnte vor der Editor-Installation nicht kompiliert werden | Unity braucht Login + Lizenz | Projektdateien zuerst „von Hand“ geschrieben, Kompilieren nach Installation per `Tools/unity-batch.sh` | Setup in Schritte ohne/mit Account-Zugang trennen |
| Freigabe-Abfrage für Bildschirmsteuerung lief ab | niemand am Mac | Arbeit über das Terminal fortgesetzt, Abfrage später erneut | Mensch-in-der-Schleife-Schritte bündeln |
| Versehentlich zweite Unity-Version (6000.6.11f1 + WebGL + Doku, > 6 GB) im Download | Hub bietet mehrere Versionen an | Download abgebrochen, Reste werden nach der Installation gelöscht; im Team **eine** festgelegte Version | Unity-Version im Repo festschreiben (`ProjectSettings/ProjectVersion.txt`) |
| GitHub oder Unity Version Control? | beide möglich | GitHub + LFS gewählt (siehe `entscheidungen.md`, E-004) | |

**Offen:** Unity-Cloud-Projekt verknüpfen (Relay, Lobby, Vivox), erster Test mit 2+ Spielern,
Team einladen, Konzeptentscheidung der Gruppe.

---

## 2026-11-26 – Konzept- und Technikrecherche

Mit Claude ein Konzeptpapier erstellt („Friendslop-Game: Konzept & Setup-Leitfaden“): Genre-Analyse,
Empfehlung Koop-Heist (1–4 Spieler gegen KI-Wachen) statt 4v4-PvP, Tech-Stack, Roadmap über 24 Wochen.
Die Gruppe hat sich noch nicht final entschieden.

---

<!-- Vorlage für neue Einträge:
## JJJJ-MM-TT – Titel
**Wer:** …
**Was:** …
**Problem → Lösung:** …
**Lehre:** …
**Links:** PR #…, Issue #…
-->
