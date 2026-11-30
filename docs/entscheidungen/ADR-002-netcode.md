# ADR-002: Netzwerk – Netcode for GameObjects (NGO) + Unity Relay/Sessions
30.11.2026 · angenommen · Paul, Claude

## Kontext
1–4 Spieler, ein Spieler hostet (kein eigener Server), Freunde sollen ohne Portfreigabe beitreten können.

## Optionen
- **NGO 2.x + Unity Transport + Multiplayer Services (Sessions/Relay)** – offiziell von Unity, Host-Client,
  Join-Code über Relay, kostenloses Kontingent für Entwicklung.
- **Photon (PUN/Fusion)** – sehr verbreitet bei Koop-Spielen, eigener Cloud-Dienst, ab gewisser CCU kostenpflichtig.
- **Mirror / FishNet** – Open Source, flexibel, Transport frei wählbar (z. B. Steam).
- **Steam P2P (Steamworks/Facepunch Transport)** – kostenlos, Einladungen über Steam-Freunde; erst
  sinnvoll, wenn das Spiel auf Steam ist.

## Entscheidung
NGO + Relay. Spielerbewegung owner-authoritative (`NetworkTransform.AuthorityMode = Owner`), alles andere
server-authoritative. Lokal/LAN über IP als einfacher Testweg.

## Folgen
- Für einen Steam-Release kann der Transport später auf Steam P2P umgestellt werden (NGO unterstützt
  austauschbare Transports) – dann entfallen Relay-Kosten.
- Owner-Auth-Bewegung ist cheat-anfällig – für ein Koop-Spiel unter Freunden akzeptabel.
