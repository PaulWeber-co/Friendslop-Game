# Überblick: Spieleentwicklung für ein Koop-„Friendslop“-Spiel

Stand: November 2026. Ziel: einordnen, was wir benutzen, welche Alternativen es gibt und worauf man beim
Start achten muss.

---

## 1. Was wir benutzen (kurz)

| Bereich | Wahl | Warum |
|---|---|---|
| Engine | **Unity 6 LTS** (6000.3.29f1), Render-Pipeline **URP** | verbreitetste Engine für Indie-Koop, C#, viele Tutorials, gute KI-Unterstützung |
| Netzwerk | **Netcode for GameObjects** + **Unity Relay/Sessions** | offiziell, Join-Code ohne Portfreigabe, Host = Spieler |
| Voice/Chat | **Vivox** (Positional-Kanal + Textkanal) | Proximity-Voice fertig eingebaut, gratis Kontingent |
| Input | New Input System | Tastatur/Maus + Gamepad, umbelegbar |
| Versionskontrolle | **GitHub + Git LFS** | Standard, Pull Requests, KI-freundlich |
| KI | **Claude Code + MCP for Unity + Unity-Skills** | Claude schreibt Code und bedient den Editor |

Begründungen und Alternativen im Detail: `docs/entscheidungen/`.

---

## 2. Engines im Vergleich

| | Unity 6 | Godot 4 | Unreal Engine 5 |
|---|---|---|---|
| Sprache | C# | GDScript, C# | C++, Blueprints (visuell) |
| Kosten | kostenlos bis Umsatzgrenze (Personal), danach Pro-Abo | komplett frei (MIT) | frei, 5 % Umsatzbeteiligung ab 1 Mio. USD |
| Stärke | riesiges Ökosystem, Asset Store, Multiplayer-Dienste, Mobile/PC/Konsole | leicht, schnell, offen, toll für 2D und kleine 3D-Spiele | High-End-Grafik, starkes Netzwerk-Replikationssystem |
| Schwäche | Firmenpolitik (Preis-Hin-und-Her 2023), schwerer als Godot | weniger fertige Online-Dienste/Assets | schwer, große Projekte, langsamer auf dem Mac |
| Typische Koop-Indies | sehr viele (Friendslop-Welle) | wachsend | eher größere Teams |

**Fazit für uns:** Unity ist die pragmatische Wahl. Godot wäre die Alternative, wenn Open Source wichtig
ist; Unreal lohnt sich erst für sehr grafiklastige Projekte.

---

## 3. Proximity-Voice: Optionen

| Lösung | Kosten | Proximity | Besonderheit |
|---|---|---|---|
| **Vivox** (unsere Wahl) | gratis Kontingent, danach nutzungsbasiert | Positional-Kanäle (Distanz, Abfall-Kurve) | Textchat inklusive, gleiche Anmeldung wie Relay |
| **Dissonance** | einmalig (Asset Store) | über Unity-AudioSource | Stimme ist „echter“ Spielsound → Hall, Wände, Funkgeräte, Monster/Wachen hören dich – sehr beliebt bei Koop-Horror |
| **Photon Voice 2** | gratis bis kleine CCU, dann Abo | ja | passt zu Photon-Netcode |
| **ODIN (4Players)** | großzügig gratis | ja, 3D | deutscher Anbieter, weniger verbreitet |
| **Steam Voice** | kostenlos | selbst bauen | nur mit Steam |
| **EOS Voice (Epic)** | kostenlos | eingeschränkt | Epic-Konto/EOS nötig |

**Gibt es „Besseres“?** Für den Prototyp ist Vivox gut. Wenn Voice zum *Gameplay-Element* wird (Stimme
hallt im Tresorraum, Funkgerät rauscht, Wachen reagieren auf Lautstärke), ist **Dissonance** oft
flexibler, weil die Stimme durch Unitys eigene Audio-Engine läuft. Wir haben den Code so gebaut, dass Voice
hinter dem `VoiceManager` gekapselt ist – ein Wechsel betrifft nur diese Klasse.

---

## 4. Artstyle – was funktioniert für kleine Teams?

Wichtigste Regel: **Konsistenz schlägt Detail.** Ein einfacher Stil, der überall gleich aussieht, wirkt
besser als gemischte, „realistische“ Assets.

| Stil | Merkmale | Aufwand | Passt zu |
|---|---|---|---|
| **Retro/PSX-Look** | niedrige Auflösung, wackelnde Vertices, Dithering, Nebel | gering (Shader + einfache Modelle) | Koop-Horror, Heist bei Nacht – sehr typisch für Friendslop |
| **Low-Poly, flache Farben** | wenige Polygone, Farbpaletten statt Texturen | gering | lustig, klar lesbar |
| **Toon/Cel-Shading** | harte Schatten, Outlines | mittel (Shader) | comicartig, freundlich |
| **Stilisiert handgemalt** | weiche Texturen, übertriebene Proportionen | hoch | wenn ein Artist im Team ist |
| **„Hässlich-süß“/Physik-Chaos** | wackelige Ragdolls, alberne Animationen | mittel | Humor durch Physik |

Praktisch:
- Kostenlose, einheitliche Asset-Quellen: **Kenney** und **Quaternius** (beide CC0), **Poly Haven**
  (Texturen/HDRIs, CC0). Kostenpflichtig, aber einheitlich: **Synty**-Packs.
- Post-Processing in URP (Volume: Farbkorrektur, Vignette, Film Grain) bringt schnell „Stimmung“.
- Früh ein **Moodboard** anlegen (Screenshots, Farbpalette) und als Team abstimmen → als ADR festhalten.
- Lesbarkeit vor Schönheit: Spieler, Beute und Gefahren müssen auf einen Blick erkennbar sein.

---

## 5. Was macht ein „Friendslop“-Koop-Spiel aus?
- **Kommunikation als Mechanik**: Proximity-Voice, Funkgeräte, getrennte Wege.
- **Emergentes Chaos**: Physik, Ragdolls, Fehler sind lustig statt frustrierend.
- **Kurze Runden** (10–20 Min.), schneller Wiedereinstieg, niedrige Einstiegshürde.
- **Streamer-tauglich**: lustige Momente sollen auch Zuschauern Spaß machen.
- **Kleiner Preis, kleiner Umfang**, dafür eine starke Idee.

Für unseren Heist z. B.: Beute ist schwer/sperrig (zu zweit tragen), Wachen hören Stimmen und Schritte,
Kameras, Alarm-Timer, ein Spieler sieht den Plan, die anderen nicht.

---

## 6. Basics & Stolperfallen beim Start

**Planung**
1. **Kernschleife** in einem Satz („Einbrechen → Beute finden → gemeinsam rausschleppen → Geld für
   Ausrüstung“). Alles andere ist zweitrangig.
2. **Scope klein halten.** Erst ein Level, ein Gegnertyp, eine Beute-Art. Dann *Vertical Slice*
   (ein kurzer Abschnitt in Endqualität), dann ausbauen.
3. **Früh und oft spielen** (Playtest-Abende). Spaß findet man durch Testen, nicht durch Planen.

**Technik**
4. **Multiplayer von Tag 1** – nachträglich vernetzen ist sehr teuer. Jede Mechanik direkt mit 2 Spielern
   testen (Multiplayer Play Mode).
5. **Server entscheidet** über Spielzustand; Clients fragen nur an (siehe `CLAUDE.md`).
6. **Prefabs statt Szenen bearbeiten**, Szenen-Owner, kleine Commits → wenig Merge-Konflikte.
7. **Performance-Budget** früh: Ziel z. B. 60 FPS auf einem Mittelklasse-Laptop. Profiler (Window →
   Analysis → Profiler) kennen.
8. **Regelmäßig Builds machen** (nicht nur im Editor testen) – manche Fehler gibt es nur im Build.

**Inhalt**
9. **Audio ist die halbe Stimmung**: Schritte, Türen, Ambient-Loops. Kostenlose Quellen: freesound.org
   (Lizenz prüfen!), Sonniss GDC-Bundles.
10. **Lizenzen dokumentieren** (Asset, Quelle, Lizenz) – spätestens bei Veröffentlichung Pflicht.

**Veröffentlichung (später)**
11. **Steam**: einmalig 100 USD pro Spiel (Steam Direct), Store-Seite früh online stellen →
    Wunschlisten sammeln. Steam Playtest für geschlossene Tests.
12. **itch.io** für frühe, kostenlose Prototypen.

**Lernen**
- Unity Learn (kostenlos): „Junior Programmer“, „Creative Core“; Netcode-Doku + Beispielprojekt
  „Boss Room“; Vivox-Doku.
- GDC-Talks auf YouTube (Game Design, Postmortems von Koop-Spielen).

---

## 7. Woran wir als Nächstes arbeiten sollten
1. Projekt öffnen, Basis-Szene erzeugen, zu zweit testen (Bewegung, Voice, Chat).
2. Game-Design-One-Pager: Kernschleife, Setting, Artstyle-Moodboard → als Issue/ADR.
3. Erste Mechanik: tragbare Beute (vernetzt, server-authoritative).
4. Erste Wache mit Noise-Hören (`INoiseListener`) – nutzt den vorbereiteten Hook.
