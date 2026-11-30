# Entscheidungen (Decision Log)

Jede wichtige Entscheidung bekommt eine Nummer. Format angelehnt an „Architecture Decision Records“:
Kontext → Entscheidung → Alternativen → Konsequenzen. Status: *vorgeschlagen*, *angenommen*, *ersetzt durch E-xxx*.
Für die Hausarbeit sind gerade die **verworfenen Alternativen** und die **Begründung** wertvoll.

---

## E-001 – Spielkonzept: Koop-Heist statt 4v4-PvP
- **Status:** vorgeschlagen (Gruppe entscheidet noch)
- **Kontext:** 6–8 Anfänger, ein Semester, Ziel möglichst Steam-Release. PvP braucht viele gleichzeitige
  Spieler, Balancing und Anti-Cheat.
- **Entscheidung:** Koop 1–4 Spieler gegen KI-Wachen; Voice ist Spielmechanik (Wachen hören Stimmen).
- **Alternativen:** 3v3/4v4 Räuber gegen Verteidiger (Pauls Ursprungsidee).
- **Konsequenzen:** Weniger Netzwerk-Komplexität, dafür KI-Wachen als Hauptaufwand.

## E-002 – Engine: Unity 6.3 LTS (6000.3.29f1)
- **Status:** angenommen (für das Mockup)
- **Kontext:** Team mit wenig Erfahrung, Mac und Windows gemischt, Multiplayer + Voice nötig.
- **Entscheidung:** Unity 6 LTS, eine fest vorgegebene Version für alle.
- **Alternativen:** Godot (frei, leicht, aber schwächeres Multiplayer-/Voice-Ökosystem),
  Unreal (stark, aber schwerer für Anfänger, große Projekte, C++).
- **Konsequenzen:** Große Lern-Community, fertige Pakete für Netcode und Voice; alle müssen exakt dieselbe
  Version nutzen.

## E-003 – Netzwerk: Netcode for GameObjects + Unity Relay/Sessions
- **Status:** angenommen (für das Mockup)
- **Kontext:** Host spielt mit (kein dedizierter Server), Freunde sollen ohne Portfreigabe beitreten.
- **Entscheidung:** NGO 2.x, Unity Transport, Relay mit Join-Code; Spielerbewegung owner-authoritative,
  Spielzustand beim Host.
- **Alternativen:** FishNet, Mirror, Photon Fusion; Steam-P2P (Facepunch.Steamworks) für später.
- **Konsequenzen:** Offizielle Unity-Lösung mit guter Doku; Steam-Anbindung später zusätzlich nötig.

## E-004 – Versionsverwaltung: GitHub + Git LFS statt Unity Version Control
- **Status:** angenommen (2026-11-30)
- **Kontext:** 6–8 Personen, kein Budget, Code-Reviews gewünscht.
- **Entscheidung:** Git auf GitHub, Git LFS für Binärdateien, Force Text + UnityYAMLMerge,
  Szenen-Owner-Regel, Prefabs statt Szenenänderungen.
- **Alternativen:** Unity Version Control (Plastic SCM): bessere Sperren für Binärdateien, aber kostenlos nur
  für wenige Nutzer/wenig Speicher.
- **Konsequenzen:** Pull Requests, Issues und Projekt-Board kostenlos; LFS-Kontingent begrenzt; keine
  zusätzliche Unity-Cloud-Synchronisation verwenden (zwei Versionsverwaltungen = Chaos).
- **Sichtbarkeit:** Repo ist vorerst öffentlich (Entscheidung Paul).

## E-005 – Voice und Chat: Vivox (Positional Channel)
- **Status:** angenommen (für das Mockup)
- **Kontext:** Proximity-Voice ist Kern des Spielgefühls.
- **Entscheidung:** Vivox 3D-Kanal (hörbar bis 32 m, volle Lautstärke bis 2 m), Push-to-Talk, Vivox-Textchat
  mit Netcode-Fallback.
- **Alternativen:** Dissonance (Asset, läuft über eigenes Netzwerk), Odin (4Players), Photon Voice, Steam Voice.
- **Konsequenzen:** Läuft über Unity-Cloud-Dienste (Account/Projekt nötig); Wechsel später möglich, weil
  Voice in `VoiceManager` gekapselt ist.

## E-006 – KI-Unterstützung: Claude Code + MCP for Unity
- **Status:** angenommen
- **Entscheidung:** Claude Code im Projektordner, MCP for Unity (CoplayDev, MIT) zur Editor-Steuerung,
  Projektregeln in `CLAUDE.md`.
- **Konsequenzen:** KI-Nutzung wird im KI-Protokoll dokumentiert (`vorlagen/ki-protokoll.md`), damit sie in
  der Hausarbeit transparent ist.
