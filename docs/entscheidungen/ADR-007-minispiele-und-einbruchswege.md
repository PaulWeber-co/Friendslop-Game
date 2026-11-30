# ADR-007: Minispiele statt "E halten", mehrere Einbruchswege, Leitern
30.11.2026 · angenommen · Paul, Claude

## Kontext
Das Spiel (Räuber gegen Wachen, 3v3/4v4) soll Spaß machen: Interaktionen wie Schloss knacken sollen kleine,
lustige Aufgaben sein (wie die Tasks in Among Us), und die Räuber sollen verschiedene Wege in die Bank haben,
damit Wachen nicht einfach eine Tür bewachen können.

## Optionen
- **Minispiele als eigene Szenen/Prefabs mit uGUI/UI Toolkit** – schön, aber viel Aufwand pro Spiel.
- **Minispiele als kleine C#-Klassen mit IMGUI-Overlay** – schnell iterierbar, ein Runner für alle, Optik schlicht.
- Minispiel **lokal** (Ergebnis = normale Interaktion an den Server) vs. **server-validiert** (jede Eingabe übers Netz).

## Entscheidung
- `Minigame`-Basisklasse + 10 Spiele (Schloss, Safe-Wählscheibe, Bohren, Kabel, Glas schneiden, Zahlencode,
  Sicherungen, Schrauben, Lotto, Rubbellos) in `Scripts/Gameplay/Minigames/`, gezeichnet per IMGUI vom
  `MinigameRunner` (Overlay, sperrt Bewegung über `PlayerController.UiBlocked`).
- Minispiele laufen **lokal**; bei Erfolg wird die normale server-autoritative Interaktion ausgelöst (ADR-006).
  Fehlversuche erzeugen Lärm (`NoiseEmitter`) – Futter für spätere KI-Wachen / aufmerksame Mitspieler.
- **Glücksspiel ist server-entschieden** (Lotto zieht der Server, echte Wahrscheinlichkeit 1 : 13.983.816 für
  6 Richtige; Rubbellos-Ergebnis beim Kauf), Auszahlung verzögert passend zur Animation.
- **Einbruchswege** (Bank): Vorderseite + Personaltür, Hintertür, Feuerleiter + Dachluke, Lüftungsschacht
  (nur geduckt), Kanalisation → Kellerwand → Kellertreppe, Waschsalon → Tresorwand. Dazu Stromkasten
  (`BankPower`): Licht, Kameras und Alarm 90 s aus. Überwachungskameras mit Live-Bild im Wachraum.
- **Leitern** als Trigger-Zone (`Ladder`), Klettern im `PlayerController` (owner-authoritative wie die Bewegung).

## Folgen
- Neues Minispiel = neue Klasse + Eintrag in `Minigame.Create`; jedes Interactable wählt per `minigame`-Feld.
- Schummeln (Minispiel überspringen) ist technisch möglich – unter Freunden akzeptabel; später kann der Server
  Mindestdauern prüfen.
- IMGUI ist ein Platzhalter-Look; für den Release auf UI Toolkit umstellen (gleiche Logik, neue Darstellung).
