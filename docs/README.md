# Projektdokumentation FriendslopGame

Dieser Ordner hält fest, **wie** wir das Spiel entwickeln – nicht nur, was der Code tut. Er ist die
Datengrundlage für spätere Hausarbeiten (z. B. „Wie organisiert sich ein kleines Team mit KI-Unterstützung
in der Spieleentwicklung?“). Deshalb gilt: **lieber knapp und sofort notieren als später rekonstruieren.**

| Datei | Inhalt | Wann pflegen |
|---|---|---|
| [Projekttagebuch.md](Projekttagebuch.md) | Chronologisches Log: was passiert ist, Probleme, Lösungen | nach jeder Arbeitssitzung (5 Min.) |
| [entscheidungen/](entscheidungen/) | Architektur-/Technikentscheidungen (ADR): Kontext, Optionen, Entscheidung, Folgen | bei jeder Entscheidung, die man später erklären muss |
| [KI-Nutzung.md](KI-Nutzung.md) | Protokoll der KI-Einsätze (Werkzeug, Zweck, Ergebnis, menschliche Prüfung) – Basis fürs KI-Verzeichnis | bei jedem nennenswerten KI-Einsatz |
| [Teamorganisation.md](Teamorganisation.md) | Rollen, Prozess (Kanban/Sprints), Git-Workflow, Definition of Done, Kommunikation | wenn sich etwas am Prozess ändert |
| [Grundlagen-Spieleentwicklung.md](Grundlagen-Spieleentwicklung.md) | Überblick: Engines, Voice-Lösungen, Artstyles, Basics & Stolperfallen | bei Bedarf |

## Was sich für die Hausarbeit später auswerten lässt
Angelehnt an die WAB „Nachvollziehbarkeit von Anforderungen in KI-gestützten Transformationsketten“
(Agile Software-Engineering, Abgabe November 2026), wo Lastenheft → Jira-Backlog → Code verglichen wurde:

- **Snapshots mit Datum**: Backlog (GitHub Issues/Projects) regelmäßig exportieren, z. B. am Ende jedes
  Sprints: `gh issue list --state all --limit 500 --json number,title,state,labels,createdAt,closedAt > docs/snapshots/issues-JJJJ-MM-TT.json`
- **Nachvollziehbarkeit**: Issue-Nummer in Branch-Namen und Commit-Messages (`#12 Wachen hören Schritte`),
  PRs mit „Closes #12“. So lässt sich Anforderung → Issue → PR → Code später lückenlos zeigen.
- **Git-Historie** ist selbst Datenquelle (`git log --since`, Commits pro Person, PR-Durchlaufzeiten).
- **KI-Anteil**: Commits, die mit KI entstanden sind, tragen `Co-Authored-By: Claude …` – zählbar.
- **Befragung** am Projektende (wie in der WAB): Wer hat KI wofür genutzt, was hat geholfen, was nicht.
