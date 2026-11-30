# ADR-004: Versionskontrolle – GitHub + Git LFS (statt Unity Version Control)
30.11.2026 · angenommen · Paul, Claude

## Kontext
Mehrere Personen arbeiten am selben Unity-Projekt; Code soll reviewbar sein; Claude Code soll mitarbeiten.

## Optionen
- **GitHub + Git LFS** – Standard, Pull Requests/Reviews, Issues/Projects-Board, Claude Code arbeitet nativ
  mit Git; LFS für große Binärdateien. Kostenloses LFS-Kontingent begrenzt.
- **Unity Version Control (Plastic SCM)** – im Editor integriert, Datei-Sperren, gut für große Binärdaten
  und Artists ohne Git-Kenntnisse; weniger verbreitet, schlechter mit KI-Werkzeugen nutzbar.
- **Perforce** – Industriestandard bei großen Studios, für uns Overkill.

## Entscheidung
GitHub + LFS, Repo `PaulWeber-co/Friendslop-Game` (vorerst öffentlich). Unity-YAML (Szenen/Prefabs) bleibt
Text (Force Text) und wird mit UnityYAMLMerge (Smart Merge) zusammengeführt. Szenen-Owner-Regel gegen Konflikte.

## Folgen
- Rohdaten (PSD-Riesen, WAV-Takes) bewusst klein halten oder außerhalb des Repos ablegen.
- Keine zweite Synchronisation parallel (Unity Cloud nur für Relay/Lobby/Vivox).
