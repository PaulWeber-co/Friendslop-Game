# ADR-003: Proximity-Voice & Textchat – Vivox
30.11.2026 · angenommen (vorläufig, Neubewertung vor Release) · Paul, Claude

## Kontext
Proximity-Voice ist Kern des Spielgefühls (wer weit weg ist, wird leiser; später: Wachen hören Stimmen).
Textchat zusätzlich.

## Optionen
| Lösung | Wie | + | – |
|---|---|---|---|
| **Vivox** (Unity) | Cloud-Voice, Positional-Kanäle | offiziell, gratis Kontingent, 3D-Kanäle + Text eingebaut, gleiche Anmeldung wie Relay | Audio läuft über Vivox-Server (kein Effekt-Mixing im Spiel wie Hall/Funkgerät ohne Umwege) |
| **Dissonance Voice Chat** | Asset (kostenpflichtig), Audio über eigenes Netcode | Stimme ist eine normale Unity-AudioSource → Hall, Verdeckung, Funkgeräte, Wachen hören leicht; bei Koop-Hits verbreitet | Kosten fürs Asset, Bandbreite über eigenen Host |
| **Photon Voice 2** | Photon-Cloud | bewährt, gut mit Photon-Netcode | eigenes Ökosystem, CCU-Kosten |
| **ODIN (4Players)** | Cloud-Voice | 3D-Audio, großzügiges Gratiskontingent | weniger verbreitet |
| **Steam Voice / EOS Voice** | Plattform-Voice | kostenlos | Plattformbindung, weniger Komfort |

## Entscheidung
Vivox für den Prototyp: schnellster Weg zu funktionierender Proximity-Voice im Unity-Ökosystem, Text inklusive.

## Folgen
- Wenn Effekte wie „Stimme durchs Funkgerät“, Hall in Räumen oder Wände dämpfen wichtig werden, Dissonance
  erneut prüfen. Vivox bietet dafür „Audio Taps“ (`Unity.Services.Vivox.AudioTaps`) als Teillösung.
- Kostenmodell vor Release prüfen (Anzahl gleichzeitiger Nutzer).
