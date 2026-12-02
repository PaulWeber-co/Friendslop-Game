# FriendslopGame

**Heist-Spiel in First-Person: Räuber gegen Wachen (3 gegen 3 bzw. 4 gegen 4), mit Proximity-Voice.**
Wer weit weg ist, ist leiser – Absprachen, Ablenkungsmanöver und lautes Chaos gehören zum Spiel.
Gebaut mit Unity 6 im Semester-Projektpraktikum.

> **Stand: erster Prototyp (Dezember 2026).** Man kann eine komplette Straßenkreuzung mit Bank und fünf
> weiteren Gebäuden begehen, Türen knacken, Safes öffnen, Beute einsammeln und zehn Minispiele spielen.
> Noch nicht da: Teams mit eigenen Rechten, Rundenziel/Fluchtwagen-Abgabe, Sound, Tests mit mehreren Clients.

**So sieht der Prototyp aus** (echte Aufnahmen aus Unity, alle Bilder in [`docs/screenshots/`](docs/screenshots/)):

| | |
|---|---|
| ![Kreuzung mit Stadtbank](docs/screenshots/01-kreuzung-ueberblick.png) | ![Schalterhalle](docs/screenshots/02-schalterhalle.png) |
| Die Kreuzung mit der Stadtbank | Schalterhalle von innen |
| ![Tresorraum](docs/screenshots/03-tresorraum.png) | ![Wachraum](docs/screenshots/04-wachraum-monitore.png) |
| Tresor mit Schließfächern und Geldpaletten | Wachraum mit Live-Kamerabildern |
| ![Einbruchsplan](docs/screenshots/05-fluchtwagen-einbruchsplan.png) | ![Safe knacken](docs/screenshots/09-ingame-safe-knacken.png) |
| Fluchtwagen mit Einbruchsplan (6 Wege) | Minispiel „Safe knacken“ |
| ![Schloss knacken](docs/screenshots/11-ingame-schloss-knacken.png) | ![Vogelperspektive](docs/screenshots/07-vogelperspektive.png) |
| Minispiel „Schloss knacken“ an der Hintertür | Die ganze Kreuzung von oben |

---

## 0. Für Neue: in 10 Minuten zum Spielen

**Was ist schon drin?**
- **Netzwerk**: Host + bis zu 7 Mitspieler, im LAN (IP) oder online per Join-Code (Unity Relay).
- **Proximity-Voice + Textchat** über Vivox (bis 2 m volle Lautstärke, ab 32 m stumm).
- **Level „Bank-Kreuzung“**: Bank mit Schalterhalle, Büro, Wachraum, Tresor und Keller; dazu Café, Juwelier,
  Späti, Waschsalon und zwei Wohnhäuser. Ampeln, Verkehr, Überwachungskameras mit Live-Bild im Wachraum.
- **Interaktion per E** (server-autoritativ): Türen, Geldautomaten, Kassen, Safes, Schließfächer, Licht, Alarm.
- **10 Minispiele** im Among-Us-Stil: Schloss knacken, Safe-Wählscheibe, Bohren, Kabel, Glas schneiden, PIN,
  Sicherungen, Lüftungsgitter, Lotto 6 aus 49, Rubbellos.
- **Sechs Wege in die Bank**: Personaltür, Hintertür, Feuerleiter → Dach, Lüftungsschacht, Gully →
  Kanalisation → Keller, Waschsalon → Tresorwand bohren. Stromkasten legt Licht/Kameras/Alarm 90 s lahm.

**Loslegen**
1. Git LFS installieren (`git lfs install`), dann klonen:
   `git clone https://github.com/PaulWeber-co/Friendslop-Game.git` (unter 100 MB; Unity legt beim ersten Öffnen noch einige GB `Library/` an).
2. **Unity Hub** installieren, kostenlose Personal-Lizenz holen, Editor **6000.3.29f1** installieren
   (Link `unityhub://6000.3.29f1/96d2fe17529c` im Browser öffnen). Details in Abschnitt 2.
3. Hub → *Add project from disk* → geklonten Ordner wählen. Der erste Start dauert einige Minuten.
4. `Assets/_Project/Scenes/Bank_Kreuzung.unity` öffnen → **Play** → links oben **Host (LAN)**.
5. Zu zweit im Editor testen: Abschnitt 4 (Multiplayer Play Mode).

**Steuerung**: WASD laufen · Maus umsehen · Leertaste springen · Shift sprinten · Strg/C ducken ·
**E** benutzen (gedrückt halten bei Haltebalken) · Esc Maus freigeben / Minispiel abbrechen · Enter Chat ·
V Push-to-Talk · P PTT an/aus · M Mikro stumm.

**Wo finde ich was?**
- Spielidee & Entscheidungen: [`docs/entscheidungen/`](docs/entscheidungen/) (ADRs), Verlauf: [`docs/Projekttagebuch.md`](docs/Projekttagebuch.md)
- Wie wir im Team arbeiten (Git, Branches, Szenen-Owner): Abschnitt 6 und [`docs/Teamorganisation.md`](docs/Teamorganisation.md)
- Regeln für Code (Netcode, Prefabs, Namenskonventionen): [`CLAUDE.md`](CLAUDE.md) – gilt für Menschen genauso
- Neu in Unity/Spieleentwicklung? [`docs/Grundlagen-Spieleentwicklung.md`](docs/Grundlagen-Spieleentwicklung.md)

Die Abschnitte 1–7 unten sind die ausführliche Referenz (entstanden beim Einrichten auf Pauls MacBook).

---

## 1. Werkzeuge & Pakete (Referenz: Pauls MacBook, Stand 30.11.2026)

| Tool | Version | Wofür |
|---|---|---|
| Homebrew | 7.0.15 | Paketmanager |
| git | 2.54.0 | Versionskontrolle |
| git-lfs | via Homebrew, `git lfs install` ausgeführt | große Dateien (Texturen, Audio, Modelle) |
| gh (GitHub CLI) | 2.104.0, eingeloggt als `PaulWeber-co` | Repo, Pull Requests |
| uv / uvx | 0.13.5 | startet den MCP-for-Unity-Server (Python) |
| Unity Hub | 4.0.2 (`/Applications/Unity Hub.app`) | Editor-Verwaltung, Lizenz |
| **Unity Editor** | **6000.3.29f1** (Unity 6 LTS) – *muss noch über den Hub installiert werden, siehe 2.* | |
| Claude Code | 2.1.300 | KI-Assistent im Terminal |

### Pakete im Projekt (`Packages/manifest.json`)
- `com.unity.netcode.gameobjects` 2.14.0 – Netcode
- `com.unity.transport` 2.7.5 – Unity Transport
- `com.unity.services.multiplayer` 2.5.0 – Sessions, Relay, Lobby
- `com.unity.services.authentication` 3.9.0, `com.unity.services.core` 1.19.1
- `com.unity.services.vivox` 16.13.0 – Voice (3D/Positional) + Textchat
- `com.unity.inputsystem` 1.20.1 – New Input System
- `com.unity.cinemachine` 3.1.8
- `com.unity.render-pipelines.universal` 17.3.0 – URP
- `com.unity.multiplayer.playmode` 2.0.2 – mehrere Spieler im Editor testen
- `com.coplaydev.unity-mcp` v10.3.0 (Git-Paket) – MCP for Unity, damit Claude den Editor steuern kann

---

## 2. Einmalige Einrichtung

1. **Unity Hub öffnen und einloggen** (Unity-Account), dann *Preferences → Licenses → Add → Get a free
   personal license*.
2. **Editor installieren**: Diesen Link im Browser öffnen – der Hub startet direkt die richtige Version:
   `unityhub://6000.3.29f1/96d2fe17529c`
   Module anhaken: **Windows Build Support (Mono)** (für Freunde auf Windows). Mac Build Support ist beim
   Mac-Editor schon dabei; *Mac Build Support (IL2CPP)* nur, falls ihr später IL2CPP-Builds wollt.
   Alternativ im Hub: *Installs → Install Editor → Archive/LTS → 6000.3.29f1*.
3. **Projekt öffnen**: Hub → *Projects → Add → Add project from disk* → geklonten Ordner (bei Paul `~/Programs/FriendslopGame`).
   Erster Start dauert (Pakete laden, Library bauen). Falls ein Dialog zum Input System kommt
   („enable the new backends?“) → **Yes**, Editor startet neu.
4. **Basis-Szene erzeugen** (nur nötig, wenn sie fehlt – im Repo ist sie schon drin; erneutes Ausführen
   überschreibt `Main.unity`): Menü **Friendslop → Setup Basis-Szene**. Das legt an:
   URP-Asset, Materialien, `Prefabs/Player.prefab`, `Settings/NetworkPrefabs.asset`, `Scenes/Main.unity`
   (Boden, Wände, Kisten, Rampe, Kriechtunnel, 4 Spawnpunkte, NetworkManager, GameBootstrap) und trägt
   die Szene in die Build Settings ein. Danach **Editor einmal neu starten** (Active Input Handling).
5. **Mikrofon erlauben**: macOS fragt beim ersten Voice-Login nach Mikrofonzugriff für Unity → erlauben
   (sonst: Systemeinstellungen → Datenschutz & Sicherheit → Mikrofon → Unity).

Danach im Terminal prüfen, dass alles fehlerfrei kompiliert (Editor dafür schließen):
```bash
cd ~/Programs/FriendslopGame && Tools/unity-batch.sh
```

---

## 3. Unity Cloud: Relay, Sessions und Vivox verknüpfen

LAN-Spiel (IP) geht sofort. Für **Online (Join-Code)** und **Voice/Chat über Vivox** muss das Projekt mit
einem Unity-Cloud-Projekt verbunden sein:

1. Im Editor: **Edit → Project Settings → Services** → Organisation wählen → **Create project ID** (oder
   bestehendes Projekt verknüpfen).
2. Im Browser **https://cloud.unity.com** → euer Projekt:
   - **Products → Relay** → *Get started / Enable* (kostenloses Kontingent reicht zum Entwickeln).
   - **Products → Lobby** → *Enable* (Sessions nutzen Lobby im Hintergrund).
   - **Products → Vivox** → *Get started* → Vivox-Setup durchklicken (Umgebung „production“ bzw. „test“).
3. Zurück im Editor: **Project Settings → Services → Vivox** – dort müssen jetzt Server/Domain/Issuer
   stehen (werden automatisch aus dem Dashboard geladen). Wenn leer: Editor neu starten / Refresh.
4. Alle Mitspieler arbeiten im selben Cloud-Projekt (Projekt-ID steht in `ProjectSettings/ProjectSettings.asset`
   und wird mit committet). Teammitglieder im Dashboard unter *Organization → Members* einladen.

---

## 4. Starten & Testen

### Allein
`Assets/_Project/Scenes/Main.unity` öffnen → **Play** → links oben „Host (LAN)“.

Steuerung: **WASD** laufen, **Maus** umsehen, **Leertaste** springen, **Shift** sprinten, **Strg/C** ducken,
**E** benutzen, **Esc** Maus freigeben (Klick fängt sie wieder), **Enter** Chat, **V** Push-to-Talk, **P** PTT an/aus,
**M** Mikro stumm.

### Mit zwei (bis vier) Spielern im Editor – Multiplayer Play Mode
1. **Window → Multiplayer → Multiplayer Play Mode**.
2. *Player 2* (ggf. 3, 4) aktivieren – es öffnen sich zusätzliche Editor-Fenster (dauert beim ersten Mal).
3. **Play** drücken. Im Hauptfenster „Host (LAN)“, in Player 2 „Join (LAN)“ (IP `127.0.0.1`, Port `7777`).
4. Für Online-Test: im Hauptfenster „Host (Relay)“ → Join-Code ablesen → in Player 2 eingeben → „Join (Code)“.

Jede Instanz bekommt automatisch ein eigenes Auth-Profil (abgeleitet vom Projektpfad), damit Vivox und
Sessions die Spieler auseinanderhalten.

### Mit Freunden
- **Build**: *File → Build Profiles* → macOS bzw. Windows → *Build*. Windows-Builds gehen vom Mac aus, wenn
  das Modul „Windows Build Support (Mono)“ installiert ist.
- Online immer über **Host (Relay)** + Join-Code – keine Portfreigabe nötig.
- Zwei Builds auf demselben Rechner: einen mit `-profile zwei` starten (sonst gleiche Spieler-ID):
  `open -n FriendslopGame.app --args -profile zwei`

### Proximity-Voice testen
Zwei Spieler verbinden, reden, auseinanderlaufen: bis 2 m volle Lautstärke, danach leiser, ab 32 m stumm.
Einstellbar am `VoiceManager` (GameBootstrap-Objekt): *Audible Distance*, *Conversational Distance*,
*Audio Fade Intensity*. Hinweis: zwei Instanzen auf demselben Mac mit demselben Mikro → Rückkopplung,
also Kopfhörer nutzen.

---

## 5. Claude + MCP for Unity

- MCP for Unity startet beim Öffnen des Editors **automatisch** einen lokalen Server
  (`http://127.0.0.1:8080/mcp`, über `uvx`) und trägt sich selbst in Claude Code (und Claude Desktop) ein.
  Status/Neustart: **Window → MCP for Unity**. Prüfen: `claude mcp list` → `UnityMCP … ✔ Connected`.
- Dann im Projektordner `claude` starten. Test: „Erzeuge einen Würfel bei (0,1,0)“.
- Eine eigene `.mcp.json` ist nicht nötig – das Plugin ersetzt sie beim Start und registriert sich selbst
  (jede Person im Team bekommt das automatisch beim ersten Öffnen des Projekts).
- Regeln für Claude stehen in `CLAUDE.md`.
- Zusätzlich sind die **offiziellen Unity-Agent-Skills** (37 Stück, z. B. Vivox, Multiplayer, URP, UI) im
  Projekt unter `.claude/skills` installiert – Claude Code nutzt sie automatisch. Aktualisieren:
  `unity skill install claude-code --local -y`
- Projektdokumentation (Tagebuch, Entscheidungen, KI-Nutzung, Grundlagen): `docs/`

**Weiterarbeiten (Reihenfolge):**
1. Unity Hub → Projekt öffnen (der MCP-Server startet mit dem Editor).
2. Terminal: `cd ~/Programs/FriendslopGame && git switch main && git pull`
3. Claude Code starten:
   - `claude -c` → **letzte Sitzung in diesem Ordner fortsetzen** (mit komplettem Verlauf)
   - `claude -r` → Liste früherer Sitzungen, eine auswählen
   - `claude` → neue Sitzung (Kontext kommt aus `CLAUDE.md`, `docs/` und Git – reicht meistens)
   Sitzungen liegen nur lokal (`~/.claude/projects/`), nicht im Repo – Teammitglieder starten ihre eigenen.

---

## 6. Git-Workflow im Team

**Repo**: https://github.com/PaulWeber-co/Friendslop-Game (aktuell öffentlich – unter Settings → General → Danger Zone auf privat stellbar). Teammitglieder unter
*Settings → Collaborators* einladen.

### Einmalig pro Rechner
```bash
brew install git-lfs && git lfs install
```
```bash
git clone https://github.com/PaulWeber-co/Friendslop-Game.git
```
Smart Merge für Unity-Dateien (Pfad an die installierte Editor-Version anpassen):
```bash
git config merge.unityyamlmerge.name "Unity SmartMerge"
git config merge.unityyamlmerge.driver "'/Applications/Unity/Hub/Editor/6000.3.29f1/Unity.app/Contents/Helpers/UnityYAMLMerge' merge -p %O %B %A %A"
git config merge.unityyamlmerge.recursive binary
```
(Windows: `C:\Program Files\Unity\Hub\Editor\6000.3.29f1\Editor\Data\Tools\UnityYAMLMerge.exe`.)
`.gitattributes` ordnet `.unity`, `.prefab`, `.asset`, `.mat`, `.meta` … diesem Merge-Treiber zu.

### Täglicher Ablauf
1. `git switch main && git pull`
2. Eigenen Branch: `git switch -c feature/kurzer-name` (z. B. `feature/wachen-ki`, `fix/ducken-clipping`)
3. Klein committen, Meta-Dateien **immer** mitnehmen (`git add -A`).
4. `git push -u origin feature/kurzer-name` → auf GitHub **Pull Request** gegen `main` öffnen
   (oder `gh pr create`). Jemand anderes schaut drüber, dann mergen.
5. `main` ist immer spielbar: vor dem PR einmal Host + Join testen.

### Git LFS
Texturen, Modelle, Audio, Video, Fonts landen automatisch in LFS (`.gitattributes`). Prüfen:
`git lfs ls-files`. Kostenloses GitHub-LFS-Kontingent ist begrenzt (Speicher/Traffic) – keine riesigen
Rohdateien (z. B. unkomprimierte WAV-Takes) einchecken, die nicht gebraucht werden.

### Szenen-Owner
Szenen lassen sich schlecht mergen. Deshalb hat jede Szene genau **eine** verantwortliche Person:

| Szene | Owner |
|---|---|
| `Scenes/Main.unity` (Test-Level) | Paul |
| `Scenes/Bank_Kreuzung.unity` (Look-Mockup, wird von „Friendslop/Mockup: Bank-Kreuzung bauen“ erzeugt) | Paul |
| *neue Szenen hier eintragen* | |

- Nur der Owner ändert die Szene. Alle anderen bauen **Prefabs** und bitten den Owner, sie einzusetzen.
- Für eigene Experimente: eigene Szene anlegen (`Scenes/Sandbox_<Name>.unity`).
- Wer eine fremde Szene doch ändern muss: vorher im Chat Bescheid geben („ich hab Main bis 18 Uhr“).

---

## Mockup „Bank-Kreuzung“ & Fremd-Assets

Szene `Scenes/Bank_Kreuzung.unity` öffnen → Play → *Host (LAN)*. Räuber starten draußen beim Fluchtwagen,
Wachen in der Bank. **E** benutzt Dinge (Türen, Geldautomat, Kassen, Safes, Beute, Licht, TV, Alarm) – vieles startet
ein **Minispiel** (Esc bricht ab). Sechs Wege in die Bank stehen auf der Tafel am Fluchtwagen (Dach, Keller über die
Kanalisation, Lüftungsschacht, Waschsalon …). Lotto spielen: Lotto-Terminal in Bank oder Späti (erst Geld abheben).
Neu erzeugen: Menü **Friendslop → Mockup: Bank-Kreuzung bauen** (überschreibt Szene und Prefabs unter
`Prefabs/Mockup`).

| Ordner | Inhalt | Lizenz |
|---|---|---|
| `Assets/ThirdParty/Kenney` | City-, Furniture-, Car-Kits (kenney.nl) | CC0 |
| `Assets/ThirdParty/ambientCG` | Texturen Holz, Marmor, Fliesen, Ziegel, Putz, Teppich … (ambientcg.com) | CC0 |
| `Assets/ThirdParty/Fonts` | Cinzel, Bebas Neue, Pacifico (Google Fonts) | SIL OFL 1.1 |
| `Assets/TextMesh Pro` | TMP Essential Resources (Unity) | Unity Companion License |

## 7. Wo was liegt

```
FriendslopGame/
  Assets/_Project/
    Scripts/Networking   NetworkBootstrap.cs (Menü Host/Join, LAN + Relay), UgsBootstrap.cs (UGS-Login)
    Scripts/Player       PlayerController.cs, PlayerInteractor.cs (E), PlayerInventory.cs, PlayerSpawnPoint.cs, MenuCamera.cs
    Scripts/Voice        VoiceManager.cs (Vivox, Proximity, PTT, Mute)
    Scripts/Chat         ChatManager.cs (Vivox-Textchat + UI), PlayerChat.cs (Netcode-Fallback)
    Scripts/Gameplay     Interaction/ (Türen, Safes, Beute, Lotto …), Minigames/ (10 Minispiele), Ambient/
                         (Ampeln, Verkehr, Kameras …), Ladder.cs, AutoDoor.cs,
                         NoiseEmitter.cs (Hook: Wachen hören Schritte/Stimmen – noch TODO)
    Scripts/UI           HudOverlay.cs
    Editor               ProjectSetup.cs (Menü „Friendslop/Setup Basis-Szene“),
                         BankMockupBuilder.cs + Mockup/ (Menü „Friendslop/Mockup: Bank-Kreuzung bauen“)
    Prefabs, Scenes, Art, Audio, Settings
  Packages/manifest.json
  ProjectSettings/        (Force Text, Visible Meta Files, Unity-Version)
  Tools/unity-batch.sh    Compile-Check / Setup im Batchmode
  CLAUDE.md               Regeln für Claude
  .claude/skills/         offizielle Unity-Skills für Claude Code
```

### Wie das Grundgerüst zusammenspielt
- `NetworkBootstrap` startet Host/Client (LAN: Unity Transport mit IP/Port; Online: `MultiplayerService`
  Session mit Relay → Join-Code). Wenn der lokale Client verbunden ist, feuert es `MatchStarted(matchId)`.
- `VoiceManager` reagiert darauf: UGS-Login → Vivox-Login → Positional-Kanal `<match>_pos`
  (`Channel3DProperties(32, 2, 1.0, InverseByDistance)`) + Textkanal `<match>_txt`; meldet laufend die
  Kopfposition des lokalen Spielers an Vivox.
- `ChatManager` schickt Text über Vivox; ist Vivox nicht verbunden, über Netcode-RPC (`PlayerChat`).
- `PlayerController` bewegt nur den eigenen Spieler (Owner); `NetworkTransform` mit *AuthorityMode = Owner*
  verteilt die Position.
- `NoiseEmitter`/`NoiseSystem`/`INoiseListener`: Schnittstelle, über die später KI-Wachen Geräusche
  (Schritte, Sprünge, Stimme) hören. Noch nicht vernetzt – siehe TODOs im Code.
