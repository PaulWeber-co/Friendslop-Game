# FriendslopGame – Hinweise für Claude

Heist-Spiel in First-Person: **Räuber gegen Wachen**, 3 gegen 3 bzw. 4 gegen 4 (max. 8 Spieler), mit **Proximity-Voice** (wer weit weg ist, ist leiser) und
Textchat. "Friendslop": chaotisch, lustig, Kommunikation ist Teil des Spiels – später sollen KI-Wachen auch
hören können, wenn Spieler laut sind oder reden. Paul schreibt Deutsch: Antworten, Doku und Code-Kommentare
auf Deutsch, Bezeichner im Code auf Englisch.

## Technik
- Unity **6000.3.29f1** (Unity 6 LTS), URP, New Input System (Active Input Handling = Both)
- Netcode for GameObjects 2.x (Client-Server, Host = Spieler), Unity Transport
- Unity Multiplayer Services (Sessions + Relay, Join-Code), Authentication (anonym)
- Vivox 16.x: Positional-Kanal (3D-Voice) + Gruppen-Textkanal pro Match
- Multiplayer Play Mode zum Testen mit mehreren Spielern im Editor
- MCP for Unity (CoplayDev) – Claude steuert den Editor über `http://127.0.0.1:8080/mcp`; das Plugin startet
  den Server beim Öffnen des Editors selbst und registriert sich in Claude Code (Status: **Window → MCP for Unity**)

## Ordnerstruktur
```
Assets/_Project/
  Scripts/Networking   NetworkBootstrap (Host/Join-Menü, LAN + Relay), UgsBootstrap (UGS-Init/Login)
  Scripts/Player       PlayerController (FPS, owner-auth), PlayerSpawnPoint, MenuCamera
  Scripts/Voice        VoiceManager (Vivox Login, Positional-Kanal, PTT/Mute)
  Scripts/Chat         ChatManager (UI + Vivox-Text), PlayerChat (Netcode-RPC-Fallback)
  Scripts/Gameplay     NoiseEmitter / NoiseSystem / INoiseListener (Hook für KI-Wachen)
  Scripts/Gameplay/Interaction  Interactable-Basis (E-Taste, server-autoritativ): Tür, Loot, LootContainer,
                       AtmMachine, DeviceToggle, AlarmSystem/-Button  · Player: PlayerInteractor, PlayerInventory
  Scripts/Gameplay/Ambient      WorldClock (Server-Zeit), Ampeln, Verkehr, Vögel, Flackern, Uhren (rein optisch)
  Scripts/Gameplay/Minigames    Minigame-Basis + 10 Minispiele, MinigameRunner (Overlay); Lotto/Rubbellos/Strom in Interaction
  Scripts/UI           HudOverlay (Platzhalter-HUD)
  Editor               ProjectSetup (Menü "Friendslop/Setup Basis-Szene"),
                       BankMockupBuilder (Menü "Friendslop/Mockup: Bank-Kreuzung bauen"),
                       Mockup/ (Kit = Baukasten, Props, Cars, Bank, Houses, City)
  Prefabs, Scenes, Art, Audio, Settings
Tools/unity-batch.sh   Batchmode-Compile-Check (`Tools/unity-batch.sh` bzw. `... setup`)
```
Alles Eigene liegt unter `Assets/_Project`. Fremd-Assets in `Assets/ThirdParty/<Anbieter>/` (z. B. Kenney, CC0), nicht mischen.
`Assets/TextMesh Pro` = TMP Essential Resources (Standardort, nicht verschieben).
Neue Interaktion = Unterklasse von `Interactable` (siehe ADR-006); Deko-Bewegung über `WorldClock`, nicht über NetworkTransform.

## Netcode-Regeln
- **Server/Host ist die Wahrheit** für Spielzustand (Beute, Alarme, Türen, Wachen, Punkte). Clients fragen per
  `[Rpc(SendTo.Server)]` an, der Server prüft und setzt `NetworkVariable`s.
- Ausnahme **Spielerbewegung**: owner-authoritative (`NetworkTransform.AuthorityMode = Owner`). Kein Code darf
  fremde Spieler bewegen, außer über ein RPC an deren Owner.
- Jede `NetworkBehaviour`-Logik prüft `IsOwner` / `IsServer` explizit; Input nur beim Owner lesen.
- RPC-Methoden enden auf `Rpc`, Parameter klein halten, keine Referenzen auf Szenenobjekte schicken
  (stattdessen `NetworkObjectReference`).
- Neue vernetzte Prefabs **immer** in `Assets/_Project/Settings/NetworkPrefabs.asset` eintragen.
- Keine `NetworkVariable`s für Dinge, die sich jeden Frame ändern, außer es ist wirklich nötig.
- Alles muss mit 1 Spieler (Host allein) und mit 8 Spielern funktionieren.

## Szenen & Prefabs
- **Prefabs statt Szenenänderungen**: Gameplay-Objekte als Prefab bauen und nur Instanzen in Szenen legen.
  Änderungen am Verhalten → im Prefab, nicht an der Szeneninstanz.
- **Szenen-Owner**: Jede Szene hat genau eine verantwortliche Person (siehe README → "Szenen-Owner").
  Szenen, die man nicht besitzt, nicht ändern – stattdessen Prefab ändern oder Owner fragen.
- `Main.unity` wird von `ProjectSetup` erzeugt; manuelle Änderungen daran gehen beim erneuten Setup verloren.
- Nach Änderungen über MCP for Unity: Szene speichern und Konsole auf Fehler prüfen.

## Konventionen
- Namespaces: `Friendslop.<Bereich>` (Networking, Player, Voice, Chat, Gameplay, UI, EditorTools)
- Private Felder `m_Name`, statische `s_Name`, serialisierte Felder `[SerializeField] camelCase`
- Asset Serialization = Force Text, Meta-Dateien sichtbar und immer mit committen
- Große Binärdateien laufen über Git LFS (`.gitattributes`); `.asset` bleibt Text
- Vor einem Commit: Projekt kompiliert ohne Fehler (Konsole oder `Tools/unity-batch.sh`)

## Dokumentation (wichtig – Grundlage für Hausarbeiten)
- Nach jeder Arbeitssitzung Eintrag in `docs/Projekttagebuch.md` (Probleme → Lösung).
- Technische Entscheidungen als ADR in `docs/entscheidungen/`.
- Jeder nennenswerte KI-Einsatz als Zeile in `docs/KI-Nutzung.md`.
- Commits/Branches/PRs mit Issue-Nummer (`#12 …`, „Closes #12“).

## Unity-Skills
Offizielle Unity-Agent-Skills liegen in `.claude/skills` (installiert mit `unity skill install claude-code --local`).
Vor Arbeiten an Vivox, Multiplayer, URP, UI usw. den passenden Skill lesen (z. B. `setup-vivox-voice-chat`,
`build-multiplayer-game`, `urp-postprocessing`, `ui-uitk`).
