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

## 30.11.2026 · Paul + Claude (Claude Code über MCP for Unity) · Look-Mockup „Bank-Kreuzung“

**Ziel:** Ein Gefühl dafür bekommen, wie das Spiel aussehen kann: kleine Straßenkreuzung mit begehbarer Bank
(Schalterhalle, Kasse 1–3, Büro, Wachraum, Tresorraum mit Safe, Türen), Viertel drumherum, Beleuchtung.
Spielidee dazu inzwischen: **Wachen gegen Räuber, 3 gegen 3 bzw. 4 gegen 4** (MaxPlayers jetzt 8).

**Vorgehen**
- Assets: Kenney City Kits (Commercial, Roads, Suburban), Furniture Kit, Car Kit – CC0, unter
  `Assets/ThirdParty/Kenney/`. Die Bank selbst ist eigenes Modell aus Grundkörpern (passt zum Low-Poly-Stil).
- Alles per Editor-Skript `BankMockupBuilder.cs` (Menü **Friendslop → Mockup: Bank-Kreuzung bauen**) →
  reproduzierbar, Szene `Scenes/Bank_Kreuzung.unity`, Prefabs unter `Prefabs/Mockup/` (Bank, ATM, Safe,
  VaultDoor, MoneyPallet, StreetLamp).
- Look: Golden Hour (tiefe warme Sonne), prozeduraler Himmel, Nebel, Straßenlaternen + Deckenlampen als
  Punktlichter (URP **Forward+**), SSAO, Post-Processing (Bloom, Tonemapping, Farbkorrektur, Vignette).
- Spawns: gerade Indizes = Räuber draußen beim Fluchtwagen, ungerade = Wachen hinter dem Schalter.

**Probleme & Lösungen**

| # | Problem | Ursache | Lösung |
|---|---|---|---|
| P9 | Kenney-Modelle völlig unterschiedlich groß | City-Kits sind Miniaturen (Straßenkachel = 1 Einheit), Furniture-Kit riesig (Wand 12,9 Einheiten) | Maße per Skript gemessen, feste Faktoren: City ×8, Möbel ×0,2, Autos ×1,7 |
| P10 | Großes braunes Rechteck vor der eigenen Kamera | Eigener Visor-Würfel liegt vor der Kamera (Bug auch in `Main`) | `PlayerController.HideOwnBody()`: eigene Renderer beim Owner nur noch als Schatten |
| P11 | Eingangstür öffnet nicht | `OverlapSphereNonAlloc` mit 8er-Puffer war schon mit Boden/Wänden voll | `AutoDoor` prüft direkt den Abstand zu allen CharacterControllern |
| P12 | Post-Processing wirkte nicht | URP-Kameras haben `renderPostProcessing` standardmäßig aus | `ProjectSetup.ConfigureCamera()` (PP + SMAA) für Menü- und Spielerkamera |
| P13 | Schrift „BANK“ las sich wie „EANK“ | 3×5-Pixelfont zu schmal | 4 Pixel breite Glyphen (Buchstaben aus Würfeln, kein TMP nötig) |

**Test:** Play → Host (über MCP): Spawn draußen, „1/8 Spieler“, Eingangstür öffnet sich, **0 Fehler**
(nur 2 harmlose Metal-Hinweise „memoryless depth“).

**Offen / nächste Schritte**
- [ ] Türen server-autoritativ (abschließen, aufbrechen) statt `AutoDoor`-Platzhalter
- [ ] Team-Zuweisung Wachen/Räuber + Team-Voice-Kanäle
- [ ] Beute aufheben/tragen, Tresor knacken, Alarm
- [ ] Bank als ProBuilder-Modell verfeinern (2. Stock, Dachzugang, Lüftungsschacht als Einstieg)

## 30.11.2026 (Nachmittag) · Paul + Claude · Mockup wird "lebendig": begehbare Häuser, Interaktion per E

**Ziel (Paul):** Proportionen zur Spielfigur, jedes Haus an der Kreuzung begehbar und bewohnt eingerichtet
(Loot für Einbrecher), Interaktion per E (ATM usw.), weniger "low res", Welt lebendiger, besseres Licht.

**Was gebaut wurde**
- **Maßstab** gemessen statt geschätzt (Spieler 1,8 m): Möbel ×0,2 (Küchenzeile 0,9 m, Bett 2,25 m),
  Kenney-Häuser ×6 (vorher ×8, Türen > 3 m), Autos ×1,3, eigene Türen 2,1–2,4 m, Decken 2,8–3,3 m.
- **5 begehbare Gebäude** + Bank, jedes mit Geschichte: *Café Kiez* (Gastraum, Küche, Lager mit Safe),
  *Juwelier Glanz* (Vitrinen, Werkstatt, großer Safe, abgeschlossen), *Späti 24/7* (Regale, Kühlschränke, ATM,
  Lager, WC), *Wohnung Heinz* (Wohnzimmer mit laufendem TV, Küche, Schlafzimmer, Bad),
  *Haus Becker* (2 Etagen mit Treppe, Kinderzimmer, Wandtresor, Garten, Auto in der Einfahrt).
- **Interaktion per E** (server-autoritativ, siehe ADR-006): Türen (abgeschlossene knacken), Geldautomaten,
  Kassen, Schubladen, Vitrinen, Safes, Schließfächer, Beute (Geld, Gold, Schmuck, Laptops …), Lichtschalter,
  Fernseher, Kaffeemaschinen, stiller Alarm + Alarm-Reset. HUD: Prompt, Haltebalken, Beutezähler.
- **Lebendige Welt:** Ampeln mit echten Phasen, Verkehr (fährt nur bei Grün), Vögel, Dampf aus Gullys und
  Schornsteinen, flackernde Neon-Schilder, laufende Uhr, Deckenventilatoren, wiegende Bäume/Fahnen/Gardinen.
- **Look:** CC0-Texturen (ambientCG: Holz, Marmor, Fliesen, Ziegel, Putz, Teppich), Schilder mit TextMeshPro
  und OFL-Fonts (Cinzel, Bebas Neue, Pacifico) statt Pixel-Würfeln, Autos mit glänzendem Lack und Scheinwerfern,
  Spots mit Schatten (kein Licht mehr durch Wände), Reflection Probe pro Innenraum, ACES-Tonemapping.

**Probleme & Lösungen**

| # | Problem | Ursache | Lösung |
|---|---|---|---|
| P14 | Böden/Wände innen dunkel und blaustichig | Eigenes Box-Mesh mit vertauschter Dreiecks-Wicklung → man sah die Innenseiten (Normalen vom Betrachter weg) | Wicklung korrigiert (Unity: sichtbare Seite = cross(b−a, c−a)) |
| P15 | Innenräume spiegeln den Himmel | Eine große Reflection Probe für die ganze Straße | Eine Probe pro Gebäude (höhere Importance) |
| P16 | Innenlicht kaum sichtbar, Decken schwarz | Spots fallen mit Abstand² ab; nur nach unten gerichtet | Faktor ×3 + schwaches Fülllicht je Lampe |
| P17 | `additionalLightsShadowResolutionTier` nicht setzbar | Property ist read-only | Über `SerializedObject` (`m_AdditionalLightsShadowResolutionTier`) |
| P18 | TMP-Ressourcen per `ImportPackage` nicht angekommen | asynchroner Import über MCP | `.unitypackage` (tar) direkt nach `Assets/TextMesh Pro` entpackt |
| P19 | Mehrere MonoBehaviours in einer Datei | Unity verlangt Dateiname = Klassenname für Szenen-/Prefab-Referenzen | Eine Klasse pro Datei |
| P20 | Bessere Autos | CC0-Alternativen (Quaternius) nur über Google Drive; Poly Pizza oft CC-BY + echte Marken | Kenney behalten, aufgewertet (Lack, Lichter, Kennzeichen, Maßstab) |

**Test:** Play → Host: 180 vernetzte Objekte gespawnt, 10 Interaktionen über den Server geprüft (Tür, Schloss
knacken, Vitrine, Diamanten, Tresortür, Alarm, Kassenschublade, Safe, TV, Licht), Beute zählt hoch,
**0 Fehler**, ~126 fps im Editor (142 Lichter, 58 mit Schatten). **Noch nicht getestet: zweiter Client.**

**Offen**
- [ ] Mehrspieler-Test (Multiplayer Play Mode, 2–4 Clients): Türen/Loot synchron?
- [ ] Teams (Wachen/Räuber) + Rechte (wer darf knacken/Alarm zurücksetzen)
- [ ] Sound (Ambiente, Türen, Alarm, Verkehr) – aktuell komplett stumm
- [ ] Beute tragen/abgeben (Fluchtwagen) statt sofort Geld
- [ ] Baked GI / Adaptive Probe Volumes für weicheres Innenlicht

## 30.11.2026 (Abend) · Paul + Claude · Minispiele, Einbruchswege, bessere Autos

**Ziel (Paul):** Türen öffnen manchmal falsch herum, Proportionen (Laptops, Pflanzen) und Anordnung prüfen, Autos
weniger "low res", Minispiele wie bei Among Us (Schloss knacken …), echtes Lotto mit winziger Gewinnchance,
mehrere Wege in die Bank (Dach, Keller, Nachbarhaus), allgemein Fehler fixen und das Spiel verbessern.

**Umgesetzt**
- **Türen** schwingen jetzt immer vom Spieler weg (Server merkt sich die Richtung) → keine falschen Richtungen mehr.
  Tresortür und Klappen behalten feste Richtungen.
- **Proportionen:** Laptop ×0,62 (vorher 53 cm breit), Zimmerpflanze ~1 m (vorher 1,3 m), Mülleimer halbiert.
  **Anordnung:** Draufsicht-Audit aller 7 Gebäude (Decken ausgeblendet); gefunden & behoben u. a.:
  Schließfächer an der Tresor-Seitenwand zeigten in die Wand, Alarmleuchte hing über der Tresordecke,
  Gemälde hing vor einem Fenster, Spinde standen im Durchgang.
- **Autos:** eigene prozedurale Modelle (Loft aus gerundeten Querschnitten: glatte Karosserie, Glaskabine, Dach,
  Felgen, Scheinwerfer, Spiegel, Stoßstangen); Varianten Limousine, Kombi, SUV, Van, Taxi, Polizei.
- **10 Minispiele** (Overlay, Esc bricht ab): Schloss knacken (Pins), Safe (Wählscheibe + Stethoskop), Bohren
  (Hitze + Reaktionstasten), Kabel verbinden, Glas schneiden, PIN/Notcode tippen, Sicherungen (Lights-Out),
  Lüftungsgitter abschrauben, **Lotto 6 aus 49** (Bank + Späti, wachsender Jackpot), **Rubbellos** (Späti).
- **Einbruchswege in die Bank:** Personaltür vorne · Hintertür · Feuerleiter → Dachluke → Leiter in den Wachraum ·
  Lüftungsschacht ins Büro (nur geduckt) · Gully an der Baustelle → Kanalisation → Kellerwand aufbrechen →
  Kellertreppe · **Waschsalon** nebenan (neues Gebäude) → Tresorwand durchbohren (sehr laut, direkt im Tresor).
- **Bankstrom:** Stromkasten (Gasse + Keller) → Licht, Kameras, Alarm 90 s aus, rote Notbeleuchtung.
  **Überwachungskameras** schwenken und zeigen ihr Live-Bild auf 5 Monitoren im Wachraum.
- Einbruchsplan-Tafel am Fluchtwagen, Leitern (Klettern im PlayerController), GPU-Instancing, weniger Schattenlichter.

**Probleme & Lösungen**

| # | Problem | Ursache | Lösung |
|---|---|---|---|
| P21 | Gullydeckel spawnt nicht ("not a registered prefab nor an in-scene placed NetworkObject") | Direkt in der Szene erzeugtes NetworkObject bekommt seine `GlobalObjectIdHash` erst, wenn die Szene gespeichert ist | Nach dem Speichern `OnValidate` aller NetworkObjects auslösen und erneut speichern |
| P22 | Kellertreppe/Gully durch Gehwegkacheln versperrt | 8×8-m-Kacheln, kein Loch möglich | Betroffene Zellen durch Boxen mit Aussparung ersetzt; Boden nur noch außerhalb des Kachelbereichs |
| P23 | Erste Autos: Säulen ragten heraus, Dach unsichtbar | Superellipse ist oben schmal, Säulen-Endpunkte außerhalb | Säulen raus, flachere Kabine (Exponent 4,2), eigenes Dachpanel |
| P24 | "PlayerLoop called recursively" im Play Mode | Kamera-Screenshots über MCP während des Spiels | Kein Spielfehler – ohne Screenshots 0 Warnungen |
| P25 | fps-Messungen schwankten 12–126 | Editor ohne Fokus wird von Unity gedrosselt | Messung im Hintergrund nicht aussagekräftig; trotzdem Instancing + weniger Schattenlichter |

**Test (Host):** 199 vernetzte Objekte, 33 Türen (14 abgeschlossen), 54 Objekte mit Minispiel; Schloss, Safe,
Lotto (Ziehung + Bezahlung), Rubbellos, Stromausfall, Kellerwand, Tresorwand, Gully, Leitern, Kamera-Monitore
geprüft. **0 Fehler/Warnungen.** Offen: echter Tastatur-Test der Minispiele durch Paul, Mehrspieler-Test.

**Offen**
- [ ] Teams + Rechte (Wachen haben Schlüssel, Räuber nicht)
- [ ] Sound (Alarm, Bohrer, Türen, Verkehr) · Wetter (optional)
- [ ] Beute tragen/abgeben am Fluchtwagen, Rundenziel

## 02.12.2026 · Paul + Claude · Prototyp für die Gruppe vorbereiten

**Ziel (Paul):** Alles sauber auf `main`, keine offenen PRs mehr, Repo als ersten Prototypen an die Gruppe schicken.

**Umgesetzt**
- Gestapelte PRs nacheinander gemergt: #3 (Bank-Mockup) → #5 (Lebendige Kreuzung) → #7 (Minispiele, Einbruchswege).
  Vor jedem Merge die Basis von #5/#7 auf `main` umgestellt; keine Konflikte, weil die Branches linear aufeinander aufbauten.
  Issues #2, #4, #6 wurden dadurch automatisch geschlossen.
- PR #1 (`docs/projektdokumentation`) geschlossen statt gemergt: Die Doku liegt auf `main` inzwischen ausführlicher
  vor (ADRs, KI-Nutzung, Teamorganisation); ein Merge hätte diese Dateien gelöscht.
- README: neuer Abschnitt „Für Neue“ (Stand des Prototyps, Loslegen in 5 Schritten, Steuerung, Wegweiser in `docs/`),
  Spielbeschreibung von „Koop 1–4“ auf „Räuber gegen Wachen, 3v3/4v4“ korrigiert, Ordnerübersicht ergänzt.

**Probleme & Lösungen**

| # | Problem | Ursache | Lösung |
|---|---|---|---|
| P26 | Gestapelte PRs (#5 auf #3, #7 auf #5) | Jeder PR zeigte auf den Branch des vorherigen | Reihenfolge einhalten, nach jedem Merge Basis des nächsten PRs auf `main` setzen, Merge-Commit statt Squash (sonst Konflikte im Stapel) |

**Offen**
- [ ] Mehrspieler-Test mit 2+ Clients
- [ ] Teams + Rechte, Rundenziel, Sound

## 10.12.2026 · Paul + Hermes · Sound, Voice, Teams und Rundenziele

**Ziel (Paul):** Feature-Branch `feature/9-sound-teams-ki-wachen`: Sound-Integration, Vivox-Voice,
Team-System (Räuber/Wache) und Rundenleitung mit Gewinnbedingungen.

**Umgesetzt**
- `AudioManager` (Sound-IDs + Pooling) und 293 Kenney-CC0-Clips importiert; Zuordnung Sounds ↔ IDs.
- Vivox-Integration: Proximity-Voice (`{match}_pos`) + Textkanal (`{match}_txt`); Sprachpegel
  fließen ans NoiseSystem (reden macht Lärm).
- Team-System: `PlayerTeam` (Räuber/Wache) als NetworkVariable, Interaktions-Rechte
  (z. B. Tresor nur für Räuber).
- Rundenleitung `RoundManager` (server-authoritativ, NetworkObject): Runde startet ab 2 Spielern;
  Räuber gewinnen bei 10.000 € Team-Beute, Wachen bei Zeitablauf oder >45 s ununterbrochen aktivem Alarm.
  HUD: Timer + Beute-Balken oben Mitte, Endergebnis mit Grund; Team-Label im HUD repariert
  (`CurrentTeam` statt defunktem `team.Team`).
- Fix: `VivoxService`-Ambiguität in `VoiceManager` (eigene Klasse vs. `Unity.Services.Vivox.VivoxService`,
  CS0104) per Using-Alias behoben.
- KI-Wachen (`AiGuard` + `AiGuardDirector`): server-authoritative NPC-Wachen, rein zur Laufzeit
  gespawnt (kein Scene-Prefab nötig — Editor bleibt eingefroren). Zustände Patrouille (Wegpunkte im
  Ring), Untersuchung (horcht ans `NoiseSystem`: Fußtritte, Reden, Alarm), Verfolgung (Sichtkegel +
  Sichtray gegen Wände, Sichtverlust → letzte bekannte Position) und Fangen (Alarm an →
  `RoundManager`-Siegbedingung „Alarm > 45 s", Räuber wird an seinen Spawnpoint teleportiert,
  12 s Cooldown). `PlayerController.All`-Registry für die Zielsuche; Director-Konfiguration
  (Anzahl, Zentrum, Radien) am NetworkObject justierbar. Standalone-Compile-Check: 0 Fehler.

**Probleme & Lösungen**

| # | Problem | Ursache | Lösung |
|---|---|---|---|
| P27 | Unity-Editor seit >24 h eingefroren (347 % CPU, kein MCP, Batch-Modus startet nicht) | Editor-Hang; hält Projekt-Lizenz und -Lock | Code-Verifikation ohne Editor: Standalone-Compile-Check mit Unitys eigenem Roslyn (`csc.dll` + `NetCoreRuntime/dotnet`) gegen `Library/ScriptAssemblies` — alle 42 Runtime-Skripte kompilieren sauber. Editor-Neustart durch Paul steht aus. |
| P28 | `VivoxService`-Ambiguität (CS0104) unbemerkt committed | Letzter Editor-Build war 30.11., Voice-Code vom 10.12. war nie kompiliert | Alias `using VivoxService = Friendslop.Networking.VivoxService;`; Compile-Check deckt solche Fälle ab |

**Offen**
- [ ] Alles im Play-Test verifizieren (Teams, Runden, Voice, Sound, KI-Wachen)
- [x] KI-Wachen: Patrouillen + Geräusch-Logik auf NoiseSystem-Hooks (10.12., `AiGuard`/`AiGuardDirector`)
- [ ] KI-Wachen Balancing im Play-Test (Sichtweite, Fang-Cooldown, Patrouillen-Radius an Bank-Layout anpassen)
- [ ] Mehrspieler-Test mit 2+ Clients (offen seit 02.12.)

---

## 10.12.2026 (Abend) · Paul + Claude (Claude Code) · Unity-Hang beim Asset-Import behoben

**Problem:** Unity blieb bei „Initial Asset Database Refresh" hängen (GUI wie Batchmode, auch mit
komplett neu gebautem `Library/`). Der Task-Manager meldete „Unity reagiert nicht".

**Diagnose (Bisect):**
1. `Library/` komplett gelöscht → Hang blieb → nicht am Cache gelegen.
2. Headless-Compile-Check (`Tools/unity-batch.sh` mit Watchdog) reproduzierte den Hang ebenfalls.
3. Assets-Packs einzeln raus/rein verschoben: `impact-sounds` und `interface-sounds` allein = OK,
   `digital-audio` allein = HANG. Eingegrenzt auf den Kenney-Audio-Pack aus Commit `a5d3582`.
4. Innerhalb des Packs: die Ordner von Kenney (Zip von 2017) hatten **schreibgeschützte Rechte
   (`dr-xr-xr-x`)** — u. a. `digital-audio/Audio`.

**Lösung:** `chmod -R u+w Assets/ThirdParty/Kenney/Audio` + kompletter Rebuild von `Library/`.
Danach: Alle drei Packs im Projekt, `Tools/unity-batch.sh` läuft durch (Exit 0, keine Compile-Fehler).
Alle 293 `.ogg`-Dateien sind vollständig im Arbeitsbaum (zustand vorher: gelöscht).

**Nebenbefund:** In den heutigen Commits fehlten die `.meta`-Dateien zu den neuen `.cs`/`.ogg`-Assets
(322 untracked). Unity hat sie beim Import erzeugt; werden jetzt nachcommittet (Projektregel:
Meta-Dateien immer mitcommitten).

**Offen**
- [ ] Play-Test im Editor (Hang ist weg, Editor lässt sich wieder öffnen)
