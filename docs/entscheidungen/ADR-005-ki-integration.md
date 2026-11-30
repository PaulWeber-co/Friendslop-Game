# ADR-005: KI-Unterstützung – Claude Code + MCP for Unity + offizielle Unity-Skills
30.11.2026 · angenommen · Paul, Claude

## Kontext
KI soll Code schreiben, den Editor bedienen (Szenen, Prefabs) und beim Lernen helfen.

## Optionen
- **Claude Code + MCP for Unity (CoplayDev, Open Source)** – Claude steuert den Editor (GameObjects, Szenen,
  Skripte, Tests) über das Model Context Protocol.
- **Unity-Agent-Skills (Unity CLI, `unity skill install`)** – offizielle Anleitungen von Unity für
  KI-Agenten (u. a. Vivox, Multiplayer, URP, UI) – verbessern die Code-Qualität.
- **Unity AI (Assistant) im Editor** – Unitys eigene KI, abhängig vom Unity-Abo/Kontingent.

## Entscheidung
Claude Code + MCP for Unity (`.mcp.json`) + Unity-Skills projektlokal in `.claude/skills` (37 Skills, mit
ins Repo, damit alle im Team dieselben haben). Regeln für Claude in `CLAUDE.md`.

## Folgen
- KI-Ergebnisse werden wie Code von Menschen behandelt: Review per Pull Request, Compile + Playtest.
- KI-Einsätze werden in `docs/KI-Nutzung.md` protokolliert (Grundlage für das KI-Verzeichnis).
