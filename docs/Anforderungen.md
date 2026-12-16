# Anforderungen: Heizungskonfigurator

Version: 0.7.0
Datum: 09.12.2026
Autor(en): Geßwagner David, Tauschek Stefan, Weißenhofer Moritz, Wiesner Felix
Auftraggeber: Tauschek Sanitär Heizung GmbH
Grundlage: `Fachliches_Konzept.md` v0.8.0, `Solution_Design.md` v0.6.0, Entwurf „Heizungs-Konfigurator" des AG (Oktober 2026). Beide genannten Markdown-Dateien liegen im selben Ordner wie dieses Dokument.

AG = Auftraggeber, Endkunde = Kunde des AG

## Legende

- **Priorität:** 1 = zwingende Grundbasis ab Projektstart, 2 = notwendige Kernfunktion, 3 = wichtig für den vollständigen Arbeitsablauf, 4 = sinnvolle Erweiterung, 5 = optional bzw. später umsetzbar
- **Bezug:** Kapitel im Fachlichen Konzept, aus dem die Anforderung stammt

---

# 1. Konfigurator (Endkunde)

Bezug: Fachkonzept „Soll-Zustand", „Fragenkatalog"

---

### KON-01 – Konfigurator ohne Anmeldung erreichbar [Prio 2]

**Beschreibung:** Der Heizungskonfigurator ist als eigener Abschnitt auf der Website des AG ohne Login oder Registrierung erreichbar.

**User Story:** Ich als Endkunde möchte den Heizungskonfigurator ohne Anmeldung verwenden können, weil ich mich schnell und unverbindlich über Heizungsoptionen informieren will.

**Akzeptanztest:**
1. Die Konfigurator-Seite lässt sich ohne Login über die Website des AG aufrufen.
2. Es wird kein Anmeldeformular angezeigt oder verlangt.

---

### KON-02 – Eingabe laut Fragenkatalog [Prio 2]

**Beschreibung:** Der Konfigurator zeigt die Fragen der aktuellen veröffentlichten Katalogversion an. Je nach Antworttyp (Auswahl, Zahl, Ja/Nein) wird das passende Eingabeelement gerendert. Alle Antworten werden beim Absenden an das Backend übermittelt.

**User Story:** Ich als Endkunde möchte Angaben zu meiner bestehenden Heizung, meinem Gebäude, Warmwasser und gewünschtem Heizsystem eingeben können, weil diese Informationen für eine passende Kostenschätzung nötig sind.

**Akzeptanztest:**
1. Bei einer Auswahlfrage werden die Antwortmöglichkeiten angezeigt und genau eine kann gewählt werden.
2. Bei einer Zahlfrage wird ein Zahleneingabefeld mit Einheit angezeigt.
3. Bei einer Ja/Nein-Frage werden zwei Optionen angezeigt.
4. Alle Antworten werden beim Absenden an das Backend übermittelt und im Lead gespeichert.

---

### KON-03 – Schritt-für-Schritt-Assistent [Prio 2]

**Beschreibung:** Der Konfigurator zeigt kurze, thematisch zusammengehörige Fragen auf einer gemeinsamen Seite an. Umfangreichere Fragen können eine eigene Seite erhalten. Die Seitenzuordnung ist im Fragenkatalog festgelegt. Der Endkunde navigiert mit „Zurück“ und „Weiter“ zwischen den sichtbaren Seiten.

**User Story:** Ich als Endkunde möchte schrittweise durch die Fragen geführt werden und meinen Fortschritt sehen, weil ich den Überblick behalten und jederzeit korrigieren möchte.

**Akzeptanztest:**
1. Sind Baujahr und beheizte Fläche derselben Seite zugeordnet, erscheinen beide Fragen gemeinsam in der festgelegten Reihenfolge. Eine allein auf der nächsten Seite angeordnete Auswahlfrage erscheint separat.
2. „Weiter“ öffnet die nächste sichtbare Seite, „Zurück“ die vorherige. Bereits eingegebene Antworten können dort geändert werden.
3. Die Fortschrittsanzeige zeigt die laufende Nummer der aktuellen Seite und die Gesamtzahl der sichtbaren Seiten. Sind nur die Seiten 1 und 3 sichtbar, zeigt sie auf Seite 3 „2 von 2“ an.
4. Ein vollständiger Testdurchlauf funktioniert ohne Fehler.

---

### KON-04 – Bedingte Folgefragen [Prio 2]

**Beschreibung:** Nach jeder Antwort prüft der Konfigurator, welche Folgefragen sichtbar sind. Eine Frage mit Einblendbedingungen erscheint, sobald mindestens eine ihrer ShowQuestion-Regeln zutrifft. Das gilt auch für Folgefragen auf derselben Seite.

**User Story:** Ich als Endkunde möchte nur die Fragen sehen, die zu meinen bisherigen Antworten passen, weil irrelevante Fragen verwirren und Zeit kosten.

**Akzeptanztest:**
1. Eine Frage mit ShowQuestion-Bedingung „heizsystem = Wärmepumpe" wird bei Auswahl „Wärmepumpe" angezeigt.
2. Dieselbe Frage wird bei Auswahl „Biomasse" übersprungen.
3. Stehen beide Fragen auf derselben Seite, erscheint oder verschwindet die Folgefrage unmittelbar nach dem Ändern der Auswahl.
4. Enthält eine Seite keine sichtbaren Fragen mehr, überspringt der Konfigurator sie in beiden Richtungen und aktualisiert die Fortschrittsanzeige. Wird eine Frage auf dieser Seite wieder sichtbar, zählt die Seite erneut mit.

---

### KON-05 – „Ich weiß nicht" als Antwort [Prio 2]

**Beschreibung:** Bei Fragen, für die ein Standardwert konfiguriert ist (`AllowUnknown = true`), wird zusätzlich die Antwort „Ich weiß nicht" angeboten. Der Konfigurator kann mit dieser Antwort fortgesetzt werden.

**User Story:** Ich als Endkunde möchte bei Fragen, die ich nicht beantworten kann, „Ich weiß nicht" wählen können, weil ich den Konfigurator trotzdem abschließen möchte.

**Akzeptanztest:**
1. Bei einer Frage mit `AllowUnknown = true` wird „Ich weiß nicht" als Option angezeigt.
2. Bei einer Frage mit `AllowUnknown = false` fehlt diese Option.
3. „Ich weiß nicht“ gilt als gültige Antwort auf diese Frage. Sind die übrigen sichtbaren Eingaben der Seite gültig, kann der Endkunde mit „Weiter“ fortfahren.

---

### KON-06 – Eingabevalidierung [Prio 2]

**Beschreibung:** Eingaben werden client- und serverseitig geprüft: Pflichtfelder dürfen nicht leer sein, Zahlenwerte müssen innerhalb der konfigurierten Grenzen (Min/Max) liegen, E-Mail-Adressen müssen ein gültiges Format haben. Fehlermeldungen sind verständlich und auf Deutsch.

**User Story:** Ich als Endkunde möchte bei fehlerhaften Eingaben sofort einen verständlichen Hinweis bekommen, weil ich Fehler direkt korrigieren und nicht erst beim Absenden erfahren möchte.

**Akzeptanztest:**
1. Ein leeres sichtbares Pflichtfeld auf der aktuellen Seite zeigt eine Fehlermeldung und verhindert „Weiter“. Ausgeblendete Pflichtfelder blockieren den Seitenwechsel nicht.
2. Eine Zahl unter dem Minimum oder über dem Maximum wird abgelehnt.
3. Eine E-Mail-Adresse ohne @ wird abgelehnt.
4. Jede Fehlermeldung ist auf Deutsch und verständlich formuliert.

---

### KON-07 – Hinweise bei ungünstigen Kombinationen [Prio 2]

**Beschreibung:** Nach jeder Antwort prüft das Frontend die aktiven ShowHint-Regeln. Treffen Bedingungen einer Hinweis-Regel zu, wird der konfigurierte Hinweistext sofort angezeigt.

**User Story:** Ich als Endkunde möchte bei unlogischen oder technisch ungünstigen Kombinationen sofort gewarnt werden, weil ich meine Eingaben korrigieren möchte, bevor ich weiterfahre.

**Akzeptanztest:**
1. Für eine aktive ShowHint-Regel (z. B. „Kühlen mit Heizkörpern") erscheint der konfigurierte Hinweistext, sobald die Bedingungen erfüllt sind.
2. Der Hinweis verschwindet, wenn die Bedingungen durch eine geänderte Antwort nicht mehr erfüllt sind.

---

### KON-08 – Kontaktdaten und Datenschutz-Zustimmung [Prio 2]

**Beschreibung:** Am Ende des Konfigurators gibt der Endkunde seine Kontaktdaten ein. Das Absenden ist nur möglich, wenn die Datenschutzbestimmungen akzeptiert wurden. Der Zeitpunkt der Zustimmung wird gespeichert. Kontaktdaten und Zustimmung sind kein Teil des Fragenkatalogs, sondern fester Bestandteil.

**User Story:** Ich als Endkunde möchte meine Kontaktdaten eingeben und den Datenschutzbestimmungen zustimmen, weil der AG mich für ein Angebot kontaktieren können soll.

**Akzeptanztest:**
1. Ohne Kontaktdaten ist das Absenden nicht möglich.
2. Ohne Datenschutz-Zustimmung ist das Absenden nicht möglich.
3. Mit Kontaktdaten und Zustimmung ist das Absenden möglich.
4. Der Zeitpunkt der Zustimmung wird in der Datenbank gespeichert.

---

### KON-09 – Rate-Limiting [Prio 2]

**Beschreibung:** Das Backend begrenzt die Anzahl der Konfigurator-Absendungen pro IP und Zeitraum, um automatisierte Anfragen einzuschränken. Die konkreten Limits sind konfigurierbar.

**User Story:** Ich als AG möchte den Konfigurator vor automatisierten Massenanfragen schützen, weil diese die Leadverwaltung mit Spam-Leads belasten würden.

**Akzeptanztest:**
1. Nach Überschreiten des konfigurierten Limits werden weitere Absendungen mit einer Fehlermeldung blockiert.
2. Nach Ablauf des Zeitfensters sind Absendungen wieder möglich.

---

### KON-10 – reCAPTCHA [Prio 3]

**Beschreibung:** Vor dem Absenden muss der Endkunde eine reCAPTCHA-Prüfung bestehen, als zusätzlicher Schutz neben dem Rate-Limiting.

**User Story:** Ich als AG möchte eine Bot-Erkennung beim Absenden, weil Rate-Limiting allein nicht alle automatisierten Anfragen verhindert.

**Akzeptanztest:**
1. Eine erfolgreiche reCAPTCHA-Prüfung erlaubt das Absenden.
2. Eine fehlgeschlagene Prüfung verhindert das Absenden mit einer verständlichen Meldung.

---

### KON-11 – Kacheldarstellung für Auswahlfragen [Prio 4]

**Beschreibung:** Auswahlfragen werden als Kacheln dargestellt. Jede Kachel zeigt den Optionstext, einen kurzen Erklärungstext und ggf. Hinweise.

**User Story:** Ich als Endkunde möchte Auswahlmöglichkeiten übersichtlich als Kacheln mit Erklärungen sehen, weil mir das die Entscheidung erleichtert.

**Akzeptanztest:**
1. Jede Auswahlfrage wird als Kacheln dargestellt.
2. Jede Kachel zeigt den Optionstext und den zugehörigen Erklärungstext.

---

### KON-12 – Hilfetext bei Fragen [Prio 4]

**Beschreibung:** Fragen mit konfiguriertem Hilfetext zeigen einen Hilfe-Button. Bei Klick wird der Hilfetext ein- bzw. ausgeblendet.

**User Story:** Ich als Endkunde möchte bei Bedarf einen Hilfetext zu einer Frage aufklappen können, weil ich nicht immer weiß, wo ich die gefragte Information finde.

**Akzeptanztest:**
1. Bei einer Frage mit Hilfetext ist ein Hilfe-Button sichtbar.
2. Klick auf den Button blendet den Hilfetext ein; erneuter Klick blendet ihn aus.
3. Bei einer Frage ohne Hilfetext wird kein Button angezeigt.

---

### KON-13 – Eingaben beim Neuladen erhalten [Prio 4]

**Beschreibung:** Bereits eingegebene Antworten werden lokal zwischengespeichert und beim Neuladen der Seite wiederhergestellt.

**User Story:** Ich als Endkunde möchte meine Eingaben nach einem versehentlichen Neuladen nicht verlieren, weil das Neueingeben frustrierend und zeitaufwendig ist.

**Akzeptanztest:**
1. Nach Neuladen der Seite (F5) sind alle zuvor eingegebenen Antworten weiterhin vorhanden.
2. Der Konfigurator öffnet die Seite mit der zuletzt beantworteten Frage und setzt an dieser Frage fort.

---

### KON-14 – Foto- und Hausplan-Upload [Prio 4]

**Beschreibung:** Der Endkunde kann Fotos vom Heizraum und einen Hausplan hochladen. Erlaubte Dateiformate und maximale Dateigröße sind konfiguriert.

**User Story:** Ich als Endkunde möchte Fotos meines Heizraums und einen Hausplan hochladen können, weil der AG damit die Situation besser einschätzen kann.

**Akzeptanztest:**
1. Fotos und Hausplan in den festgelegten Formaten und Größen können hochgeladen werden.
2. Zu große oder falsche Dateitypen werden mit einer Fehlermeldung abgelehnt.
3. Hochgeladene Dateien sind dem Lead zugeordnet und in der Detailansicht abrufbar.

---

### KON-15 – Optionale Bemerkungen [Prio 4]

**Beschreibung:** Vor dem Absenden kann der Endkunde optional einen Freitext als sonstige Bemerkungen eingeben. Der Text wird im Lead gespeichert und in der Detailansicht angezeigt, aber nicht in Regeln ausgewertet.

**User Story:** Ich als Endkunde möchte zusätzliche Anmerkungen hinterlassen können, weil manche Wünsche nicht durch die vorgegebenen Fragen abgedeckt sind.

**Akzeptanztest:**
1. Ein eingegebener Bemerkungstext erscheint unverändert in der Lead-Detailansicht.
2. Die Konfiguration lässt sich auch ohne Bemerkung absenden.

---

# 2. Pflege von Fragen und Regeln

Bezug: Fachkonzept „Fragenkatalog", „Pflege von Fragen und Regeln"

---

### FRG-01 – Fragen und Regeln in der Datenbank [Prio 1]

**Beschreibung:** Fragen, Antwortoptionen, Einblendbedingungen und Regeln sind als Datensätze in der Datenbank gespeichert. Änderungen erfordern keinen neuen Code und kein Deployment.

**User Story:** Ich als Administrator möchte Fragen und Regeln in der Datenbank verwalten, weil Änderungen am Konfigurator ohne Programmierung möglich sein sollen.

**Akzeptanztest:**
1. Fragen, Antwortoptionen, Einblendbedingungen und Regeln lassen sich in der Datenbank finden.
2. Eine Änderung an einer Frage in der Datenbank wirkt sich nach dem Veröffentlichen im Konfigurator aus, ohne dass Code geändert oder neu deployt wurde.

---

### FRG-02 – Lead bewahrt den Stand zum Anfragezeitpunkt [Prio 1]

**Beschreibung:** Ein Lead verweist auf die Katalogversion (`CatalogVersionId`), mit der er erstellt wurde. Antworten verweisen auf Fragen der Version, Bausteinname und -preis werden kopiert. Spätere Änderungen an Fragen oder Regeln wirken sich nicht auf bestehende Leads aus.

**User Story:** Ich als Mitarbeiter möchte sehen, welche Fragen und Regeln zum Zeitpunkt der Kundenanfrage galten, weil ich die Kostenschätzung nachvollziehen können muss.

**Akzeptanztest:**
1. Ein gespeicherter Lead zeigt nach Änderung einer Frage weiterhin den ursprünglichen Fragetext.
2. Ein gespeicherter Lead zeigt nach Änderung einer Regel weiterhin die damals zutreffenden Regeln.
3. Eine Preisänderung eines Bausteins verändert die Kostenschätzung bestehender Leads nicht.

---

### FRG-03a – Frage anlegen [Prio 3]

**Beschreibung:** Administrator und Geschäftsführer legen im Entwurf für jede neue Frage Key, Fragetext, Antworttyp, Position und Seitennummer fest. Je nach Antworttyp kommen Antwortmöglichkeiten (Auswahl) bzw. Einheit, Min und Max (Zahl) hinzu.

**User Story:** Ich als Administrator möchte eine neue Frage im Fragenkatalog anlegen, weil sich die Anforderungen an die Heizungskonfiguration ändern können.

**Akzeptanztest:**
1. Eine Auswahlfrage kann mit Key, Fragetext, Position, Seitennummer und Antwortmöglichkeiten angelegt werden.
2. Eine Zahlfrage kann mit Key, Fragetext, Position, Seitennummer, Einheit, Min und Max angelegt werden.
3. Eine Ja/Nein-Frage kann mit Key, Fragetext, Position und Seitennummer angelegt werden.
4. Die neue Frage ist im Entwurf gespeichert.

---

### FRG-03b – Frage bearbeiten [Prio 3]

**Beschreibung:** Administrator und Geschäftsführer können im Entwurf Fragetext, Hilfetext, Antwortoptionen, Antworttyp, „Ich weiß nicht“ mit Standardwert, Position und Seitennummer einer Frage bearbeiten.

**User Story:** Ich als Administrator möchte bestehende Fragen anpassen können, weil sich Formulierungen oder Antwortmöglichkeiten ändern.

**Akzeptanztest:**
1. Der Fragetext, Hilfetext und die Antwortoptionen können geändert und gespeichert werden.
2. Der Antworttyp kann geändert werden; die Prüfung (FRG-10d) meldet daraufhin ggf. unpassende Vergleiche in Regeln.
3. Änderungen sind nur im Entwurf wirksam, nicht im öffentlichen Konfigurator.

---

### FRG-03c – Fragen neu anordnen [Prio 3]

**Beschreibung:** Administrator und Geschäftsführer können Fragen im Entwurf verschieben und einer Seite zuordnen. Die Position bestimmt die Reihenfolge im gesamten Katalog. Fragen mit derselben Seitennummer erscheinen gemeinsam.

**User Story:** Ich als Administrator möchte die Reihenfolge der Fragen ändern können, weil eine logische Abfolge den Konfigurator verständlicher macht.

**Akzeptanztest:**
1. Eine Frage kann per Drag-and-Drop oder äquivalenter Funktion an eine andere Position verschoben werden.
2. Eine Frage kann einer anderen Seite zugeordnet werden. Nach dem Veröffentlichen zeigt der Konfigurator die Fragen in der neuen Reihenfolge und Gruppierung.

---

### FRG-03d – Frage deaktivieren und löschen [Prio 3]

**Beschreibung:** Administrator und Geschäftsführer können Fragen deaktivieren (`IsActive = false`) oder aus dem Entwurf löschen. Deaktivierte Fragen werden im Konfigurator nicht angezeigt und nicht in der Berechnung berücksichtigt.

**User Story:** Ich als Administrator möchte Fragen deaktivieren oder entfernen können, weil veraltete Fragen den Konfigurator unnötig verlängern.

**Akzeptanztest:**
1. Eine deaktivierte Frage wird im Konfigurator nach Veröffentlichung nicht angezeigt.
2. Eine gelöschte Frage ist im Entwurf nicht mehr vorhanden.
3. Bestehende Leads, die die Frage noch enthalten, bleiben unverändert.

---

### FRG-03e – Rollenprüfung bei Fragenpflege [Prio 3]

**Beschreibung:** Mitarbeiter können Fragen und Regeln in der Verwaltungskonsole nur ansehen. Nur Administrator und Geschäftsführer haben Schreibrechte. Die Prüfung erfolgt serverseitig.

**User Story:** Ich als Geschäftsführer möchte sicherstellen, dass nur berechtigte Benutzer den Fragenkatalog ändern, weil fehlerhafte Änderungen die Kostenschätzung verfälschen könnten.

**Akzeptanztest:**
1. Ein Administrator kann Fragen anlegen, bearbeiten und löschen.
2. Ein Geschäftsführer kann Fragen anlegen, bearbeiten und löschen.
3. Ein Mitarbeiter sieht die Fragen, aber alle Bearbeitungsoptionen sind gesperrt.
4. API-Anfragen eines Mitarbeiters zum Ändern werden mit HTTP 403 abgelehnt.

---

### FRG-04a – Einblendbedingungen festlegen [Prio 3]

**Beschreibung:** Zu jeder Frage können Einblendbedingungen konfiguriert werden (als ShowQuestion-Regeln). Die Frage wird im Konfigurator nur angezeigt, wenn mindestens eine Bedingung erfüllt ist.

**User Story:** Ich als Administrator möchte festlegen, unter welchen Bedingungen eine Frage angezeigt wird, weil nicht jede Frage für jede Heizungskonfiguration relevant ist.

**Akzeptanztest:**
1. Für eine Frage kann eine ShowQuestion-Regel mit Bedingungen konfiguriert werden.
2. Nach dem Veröffentlichen wird die Frage im Konfigurator nur angezeigt, wenn die Bedingungen erfüllt sind.

---

### FRG-04b – Hilfetexte festlegen [Prio 3]

**Beschreibung:** Zu jeder Frage kann ein optionaler Hilfetext hinterlegt werden, der im Konfigurator angezeigt wird (siehe KON-12).

**User Story:** Ich als Administrator möchte Hilfetexte zu Fragen hinterlegen, weil Endkunden nicht immer wissen, wo sie die gefragte Information finden.

**Akzeptanztest:**
1. Für eine Frage kann ein Hilfetext eingegeben und gespeichert werden.
2. Nach dem Veröffentlichen ist der Hilfetext im Konfigurator bei der Frage abrufbar.

---

### FRG-04c – Standardwerte für „Ich weiß nicht" festlegen [Prio 3]

**Beschreibung:** Für Fragen, bei denen „Ich weiß nicht" angeboten wird, kann `AllowUnknown` aktiviert und ein Standardwert (`DefaultValue`) hinterlegt werden. Der Standardwert wird bei der Berechnung verwendet und als Annahme im Lead und PDF festgehalten.

**User Story:** Ich als Administrator möchte Standardwerte für unbeantwortete Fragen festlegen, weil die Kostenschätzung auch bei fehlenden Angaben funktionieren soll.

**Akzeptanztest:**
1. Für eine Frage kann `AllowUnknown` aktiviert und ein Standardwert gespeichert werden.
2. Bei „Ich weiß nicht" wird der Standardwert in der Berechnung verwendet.
3. Die Annahme wird im Lead und im PDF als solche gekennzeichnet.

---

### FRG-05 – Fragenmerkmale [Prio 3]

**Beschreibung:** Jede Frage hat einen Key, einen Fragetext, einen Antworttyp (Auswahl, Zahl, Ja/Nein), eine Position, eine Seitennummer (`PageNumber`) und ein Aktiv-Kennzeichen. Der Hilfetext ist optional. Ist `AllowUnknown` aktiviert, muss ein Standardwert hinterlegt sein. Auswahlfragen haben eine Liste von Antwortmöglichkeiten, Zahlfragen eine Einheit, ein Minimum und ein Maximum. Freitextfragen gibt es nicht.

**User Story:** Ich als Administrator möchte alle Merkmale einer Frage konfigurieren können, weil verschiedene Fragetypen unterschiedliche Eingabeelemente und Validierungen benötigen.

**Akzeptanztest:**
1. Eine Auswahlfrage kann mit Antwortmöglichkeiten angelegt werden; der Konfigurator zeigt eine Auswahl.
2. Eine Zahlfrage kann mit Einheit, Min und Max angelegt werden; der Konfigurator zeigt ein Zahleneingabefeld und prüft die Grenzen.
3. Eine Ja/Nein-Frage kann angelegt werden; der Konfigurator zeigt zwei Optionen.
4. Freitextfragen sind im Antworttyp nicht auswählbar.

---

### FRG-06 – Key-Eindeutigkeit pro Version [Prio 3]

**Beschreibung:** In einer Version befüllt jeder Key genau eine Frage. Eine neue Frage kann einen bestehenden Key übernehmen; bestehende Regeln für diesen Key gelten dann automatisch für die neue Frage.

**User Story:** Ich als Administrator möchte sicherstellen, dass jeder Key eindeutig ist, weil Regeln sich auf Keys beziehen und uneindeutige Keys zu falschen Ergebnissen führen.

**Akzeptanztest:**
1. Ein Entwurf mit zwei aktiven Fragen, die denselben Key verwenden, kann nicht veröffentlicht werden (siehe FRG-10c).
2. Eine neue Frage mit einem bestehenden Key wird von vorhandenen Regeln für diesen Key erfasst.

---

### FRG-07a – Regel mit Bedingungsgruppen anlegen [Prio 3]

**Beschreibung:** Eine Regel besteht aus einem Namen, Bedingungen und einer Aktion. Bedingungen werden in Gruppen zusammengefasst: innerhalb einer Gruppe UND, zwischen Gruppen ODER. Jede Bedingung vergleicht einen Key mit einem Wert. Der Vergleichsoperator richtet sich nach dem Antworttyp: Zahl → gleich, ungleich, kleiner, kleiner gleich, größer, größer gleich; Auswahl → gleich, ungleich; Ja/Nein → ist Ja, ist Nein; alle → wurde mit „Ich weiß nicht" beantwortet.

**User Story:** Ich als Administrator möchte Regeln mit flexiblen Bedingungen erstellen, weil die Auswahl von Bausteinen und Folgefragen von verschiedenen Antwortkombinationen abhängt.

**Akzeptanztest:**
1. Eine Regel mit einer Bedingungsgruppe (mehrere Bedingungen mit UND) kann angelegt werden.
2. Eine Regel mit mehreren Gruppen (ODER-Verknüpfung) kann angelegt werden.
3. Vergleiche, die nicht zum Antworttyp passen (z. B. „größer" bei Auswahl), sind nicht auswählbar.

---

### FRG-07b – Aktion „Baustein mit fester Menge" [Prio 3]

**Beschreibung:** Eine Regel mit der Aktion `AddComponentFixed` verweist auf einen Baustein (`ComponentId`) und eine feste Menge (`FixedQuantity`). Treffen die Bedingungen zu, wird der Baustein mit dieser Menge zur Konfiguration hinzugefügt.

**User Story:** Ich als Administrator möchte über Regeln festlegen, welcher Baustein in welcher Menge hinzugefügt wird, weil die Zusammenstellung der Heizung von den Angaben des Endkunden abhängt.

**Akzeptanztest:**
1. Eine Regel mit Aktion `AddComponentFixed`, einem Baustein und einer Menge kann angelegt werden.
2. Bei zutreffender Bedingung wird der Baustein mit der Menge in die Konfiguration aufgenommen.

---

### FRG-07c – Aktion „Folgefrage einblenden" [Prio 3]

**Beschreibung:** Eine Regel mit der Aktion `ShowQuestion` verweist auf eine Zielfrage (`TargetQuestionId`). Die Zielfrage wird nur angezeigt, wenn mindestens eine ShowQuestion-Regel für sie zutrifft.

**User Story:** Ich als Administrator möchte steuern, welche Fragen nur unter bestimmten Bedingungen angezeigt werden, weil nicht alle Fragen für jede Konfiguration relevant sind.

**Akzeptanztest:**
1. Eine Regel mit Aktion `ShowQuestion` und Zielfrage kann angelegt werden.
2. Die Zielfrage wird im Konfigurator nur angezeigt, wenn die Bedingung erfüllt ist; andernfalls wird sie übersprungen.

---

### FRG-07d – Aktion „Hinweis an den Endkunden" [Prio 3]

**Beschreibung:** Eine Regel mit der Aktion `ShowHint` enthält einen Hinweistext (`HintText`). Treffen die Bedingungen zu, wird der Hinweis dem Endkunden während der Eingabe angezeigt (siehe KON-07).

**User Story:** Ich als Administrator möchte Hinweise bei bestimmten Antwortkombinationen konfigurieren, weil Endkunden auf unlogische oder ungünstige Kombinationen aufmerksam gemacht werden sollen.

**Akzeptanztest:**
1. Eine Regel mit Aktion `ShowHint` und Hinweistext kann angelegt werden.
2. Der Hinweistext wird im Konfigurator angezeigt, sobald die Bedingungen erfüllt sind.

---

### FRG-07e – Aktion „Persönliche Beratung" [Prio 3]

**Beschreibung:** Eine Regel mit der Aktion `PersonalConsultation` markiert den Lead als beratungsbedürftig (`NeedsConsultation = true`). Es wird kein automatisches Angebot erstellt (siehe BAU-06).

**User Story:** Ich als Administrator möchte bestimmte Konfigurationen für eine persönliche Beratung markieren, weil manche Fälle nicht automatisiert bewertet werden können.

**Akzeptanztest:**
1. Eine Regel mit Aktion `PersonalConsultation` kann angelegt werden.
2. Bei zutreffender Regel wird der Lead als beratungsbedürftig markiert und es wird keine automatische Kostenschätzung erstellt.

---

### FRG-08 – Regeln aktivieren und deaktivieren [Prio 3]

**Beschreibung:** Jede Regel kann im Entwurf einzeln aktiviert oder deaktiviert werden (`IsActive`). Deaktivierte Regeln bleiben erhalten, werden aber bei der Berechnung nicht angewendet.

**User Story:** Ich als Administrator möchte Regeln vorübergehend deaktivieren können, weil ich sie testen oder saisonbedingt ausschalten möchte, ohne sie zu löschen.

**Akzeptanztest:**
1. Eine deaktivierte Regel wird bei einem Testdurchlauf nicht angewendet, obwohl ihre Bedingungen erfüllt sind.
2. Nach erneutem Aktivieren und Veröffentlichen wird sie wieder angewendet.

---

### FRG-09 – Entwurfsmechanismus [Prio 3]

**Beschreibung:** Änderungen an Fragen und Regeln werden in einem Entwurf (`CatalogVersion` mit `Status = Draft`) gesammelt. Der öffentliche Konfigurator verwendet weiterhin die letzte veröffentlichte Version, bis der Entwurf bestätigt wird. Gibt es keinen Entwurf, wird er aus der letzten veröffentlichten Version kopiert.

**User Story:** Ich als Administrator möchte Änderungen zunächst in einem Entwurf sammeln, weil unfertige Änderungen den laufenden Konfigurator nicht beeinflussen dürfen.

**Akzeptanztest:**
1. Solange der Entwurf nicht veröffentlicht ist, verwendet der Konfigurator die zuletzt veröffentlichte Version.
2. Änderungen im Entwurf sind im öffentlichen Konfigurator nicht sichtbar.
3. Gleichzeitige Bearbeitung durch zwei Benutzer wird mit Hinweis abgelehnt (Concurrency-Token).

---

### FRG-10a – Validierung: Key ohne aktive Frage [Prio 3]

**Beschreibung:** Vor dem Veröffentlichen prüft das System, ob jeder in Regelbedingungen verwendete Key von genau einer aktiven Frage befüllt wird.

**User Story:** Ich als Administrator möchte gewarnt werden, wenn eine Regel einen Key verwendet, den keine aktive Frage befüllt, weil solche Regeln nie greifen würden.

**Akzeptanztest:**
1. Ein Entwurf mit einer Regel, die einen Key referenziert, den keine aktive Frage befüllt, wird mit verständlicher Fehlermeldung abgelehnt.
2. Der Fehler benennt die betroffene Regel und den fehlenden Key.

---

### FRG-10b – Validierung: Entfernte Antwortoption oder inaktiver Baustein [Prio 3]

**Beschreibung:** Vor dem Veröffentlichen prüft das System, ob Regelbedingungen auf entfernte Antwortoptionen verweisen oder ob Baustein-Regeln auf inaktive oder nicht vorhandene Bausteine verweisen.

**User Story:** Ich als Administrator möchte gewarnt werden, wenn Regeln auf nicht mehr vorhandene Optionen oder Bausteine verweisen, weil solche Regeln zu falschen Ergebnissen führen.

**Akzeptanztest:**
1. Ein Entwurf mit einer Bedingung, die eine entfernte Antwortoption referenziert, wird mit Fehlermeldung abgelehnt.
2. Ein Entwurf mit einer Baustein-Regel, die auf einen inaktiven Baustein verweist, wird mit Fehlermeldung abgelehnt.

---

### FRG-10c – Validierung: Doppelt belegter Key [Prio 3]

**Beschreibung:** Vor dem Veröffentlichen prüft das System, ob ein Key von mehr als einer aktiven Frage befüllt wird.

**User Story:** Ich als Administrator möchte gewarnt werden, wenn mehrere Fragen denselben Key befüllen, weil die Zuordnung der Antwort dann uneindeutig wäre.

**Akzeptanztest:**
1. Ein Entwurf mit zwei aktiven Fragen, die denselben Key verwenden, wird mit Fehlermeldung abgelehnt.
2. Der Fehler benennt die betroffenen Fragen und den doppelten Key.

---

### FRG-10d – Validierung: Unpassender Vergleichsoperator [Prio 3]

**Beschreibung:** Vor dem Veröffentlichen prüft das System, ob der Vergleichsoperator jeder Bedingung zum Antworttyp der befüllenden Frage passt.

**User Story:** Ich als Administrator möchte gewarnt werden, wenn ein Vergleich nicht zum Antworttyp passt, weil solche Bedingungen nicht auswertbar sind.

**Akzeptanztest:**
1. Ein Entwurf mit einer Bedingung „größer" auf eine Auswahlfrage wird mit Fehlermeldung abgelehnt.
2. Ein Entwurf mit einer Bedingung „gleich" auf eine Ja/Nein-Frage wird mit Fehlermeldung abgelehnt.

---

### FRG-10e – Validierung der Fragen- und Seitenreihenfolge [Prio 3]

**Beschreibung:** Vor dem Veröffentlichen prüft das System, ob die Seitennummern in der Reihenfolge der Fragen gleich bleiben oder steigen. ShowQuestion-Regeln dürfen nur Keys von Fragen mit kleinerer Position als die Zielfrage verwenden, auch innerhalb einer Seite. Das System erkennt zirkuläre Abhängigkeiten.

**User Story:** Ich als Administrator möchte gewarnt werden, wenn Folgefragen sich gegenseitig bedingen oder vor ihrer Bedingungsfrage stehen, weil der Konfigurator sie sonst nicht korrekt anzeigen kann.

**Akzeptanztest:**
1. Eine ShowQuestion-Regel, deren Bedingung einen Key einer Frage mit größerer Position als die Zielfrage verwendet, wird gemeldet.
2. Zwei Fragen, die sich gegenseitig einblenden, werden gemeldet.
3. Die Seitenfolge 1, 1, 2 ist zulässig. Bei 1, 2, 1 meldet das System die betroffene Frage und verhindert die Veröffentlichung.
4. Eine Folgefrage darf auf derselben Seite wie die Frage stehen, von der sie abhängt, sofern diese in der Reihenfolge vor ihr steht.

---

### FRG-11 – Testmodus [Prio 3]

**Beschreibung:** Im Testmodus kann der Entwurf mit Beispielantworten durchgespielt werden. Das Backend führt dieselbe Berechnung wie beim Absenden aus und liefert eingeblendete Fragen, zutreffende Regeln, Bausteine und Kostenspanne. Es wird kein Lead erzeugt.

**User Story:** Ich als Administrator möchte den Entwurf mit Testdaten durchspielen, weil ich vor dem Veröffentlichen prüfen möchte, ob die Regeln die erwarteten Ergebnisse liefern.

**Akzeptanztest:**
1. Für vorbereitete Beispielantworten zeigt der Testmodus die erwarteten eingeblendeten Fragen.
2. Der Testmodus zeigt die zutreffenden Regeln, Bausteine und Kostenspanne.
3. Es wird kein Lead in der Datenbank erzeugt.

---

### FRG-12 – Versionierung mit Änderungsliste [Prio 3]

**Beschreibung:** Jede Veröffentlichung erzeugt eine neue, unveränderliche Version mit: fortlaufender Versionsnummer, Zeitpunkt, Benutzer, optionalem Kommentar. Eine Änderungsliste wird durch Vergleich mit der vorherigen Version über die stabilen IDs berechnet (neue, geänderte, verschobene, aktivierte, deaktivierte, gelöschte Fragen und Regeln).

**User Story:** Ich als Geschäftsführer möchte nachvollziehen können, wer wann was geändert hat, weil die Änderungshistorie für Qualitätssicherung und Rückverfolgbarkeit wichtig ist.

**Akzeptanztest:**
1. Nach dem Veröffentlichen existiert eine neue Version mit Versionsnummer, Zeitpunkt und Benutzer.
2. Ein optionaler Kommentar kann beim Veröffentlichen eingegeben werden.
3. Die Änderungsliste zeigt neue, geänderte, verschobene, aktivierte, deaktivierte und gelöschte Fragen und Regeln.

---

### FRG-13 – Frühere Versionen einsehen und wiederherstellen [Prio 5]

**Beschreibung:** Veröffentlichte Versionen können eingesehen werden. Eine frühere Version kann als neuer Entwurf wiederhergestellt werden; erst das Veröffentlichen erzeugt die neue Version. Bestehende Versionen werden nicht verändert.

**User Story:** Ich als Administrator möchte frühere Versionen einsehen und wiederherstellen können, weil ich bei problematischen Änderungen zum vorherigen Stand zurückkehren möchte.

**Akzeptanztest:**
1. Eine frühere Version lässt sich mit allen Fragen und Regeln anzeigen.
2. Das Wiederherstellen erzeugt einen Entwurf mit dem Inhalt der alten Version.
3. Bestehende Versionen bleiben unverändert.
4. Erst das Veröffentlichen des Entwurfs erzeugt eine neue Version.

---

# 3. Bausteine und Kostenschätzung

Bezug: Fachkonzept „Bausteine"

---

### BAU-08 – Bausteinmerkmale [Prio 1]

**Beschreibung:** Ein Baustein hat die Merkmale Artikelnummer, Bezeichnung, Text, Preis und Aktiv. Artikelnummer, Bezeichnung, Text und Preis stammen aus der Firmendatenbank und werden über die API-Schnittstelle übernommen.

**User Story:** Ich als Administrator möchte alle Bausteine mit ihren Merkmalen sehen, weil ich prüfen muss, welche Produkte für den Konfigurator verfügbar sind.

**Akzeptanztest:**
1. Für jeden Baustein sind Artikelnummer, Bezeichnung, Text, Preis und Aktiv gespeichert.
2. Alle fünf Merkmale können ausgelesen werden.

---

### BAU-03 – Bausteinauswahl über Regeln [Prio 2]

**Beschreibung:** Bausteine werden ausschließlich über Regeln der Form „Bedingung → Baustein, Menge" (`AddComponentFixed`) gewählt. Liefern mehrere zutreffende Regeln denselben Baustein, werden die Mengen addiert. Nur aktive Bausteine werden berücksichtigt.

**User Story:** Ich als Endkunde möchte, dass meine Angaben automatisch zu den passenden Bausteinen führen, weil ich keine Fachkenntnisse über Heizungskomponenten habe.

**Akzeptanztest:**
1. Für jede zutreffende Regel wird der Baustein mit der festgelegten Menge aufgenommen.
2. Liefern zwei Regeln denselben Baustein, erscheint er einmal mit der Summe der Mengen.
3. Ein inaktiver Baustein wird nicht aufgenommen, auch wenn die Regel zutrifft.

---

### BAU-04 – Kostenspanne berechnen [Prio 2]

**Beschreibung:** Das System berechnet eine Kostenspanne (von–bis): Summe aus Preis × Menge aller ausgewählten Bausteine, abzüglich des vom AG festgelegten Prozentsatzes (Untergrenze) bzw. zuzüglich des vom AG festgelegten Prozentsatzes (Obergrenze). Der Prozentsatz ist konfigurierbar, aber nicht vom Team festzulegen.

**User Story:** Ich als Endkunde möchte eine unverbindliche Preisspanne sehen, weil ich die ungefähren Kosten meiner Heizung kennen möchte, bevor ich den AG kontaktiere.

**Akzeptanztest:**
1. Die Untergrenze entspricht der Summe aus Preis × Menge abzüglich des konfigurierten Prozentsatzes.
2. Die Obergrenze entspricht der Summe aus Preis × Menge zuzüglich des konfigurierten Prozentsatzes.
3. Bei `NeedsConsultation = true` wird keine Kostenspanne berechnet.

---

### BAU-05 – Standardwert bei „Ich weiß nicht" in der Berechnung [Prio 2]

**Beschreibung:** Wählt der Endkunde „Ich weiß nicht", verwendet das Backend den konfigurierten Standardwert (`DefaultValue`) für die Regelauswertung. Die Verwendung wird als Annahme im Lead und PDF festgehalten. Für den Vergleich `IsUnknown` zählt die ursprüngliche Angabe.

**User Story:** Ich als Endkunde möchte auch bei unbekannten Angaben eine Kostenschätzung erhalten, weil eine grobe Einschätzung besser ist als gar keine.

**Akzeptanztest:**
1. Bei „Ich weiß nicht" wird der Standardwert für die Regelauswertung verwendet.
2. Die Annahme wird im Lead als solche gespeichert (`IsUnknown = true`).
3. Die Annahme wird im PDF als solche ausgewiesen.

---

### BAU-06 – Persönliche Beratung statt automatischem Angebot [Prio 2]

**Beschreibung:** Trifft eine Regel `PersonalConsultation` zu oder wurde kein Baustein ausgewählt, wird kein automatisches Angebot erstellt. Der Lead wird als beratungsbedürftig markiert (`NeedsConsultation = true`).

**User Story:** Ich als AG möchte bei Sonderfällen kein automatisches Angebot erstellen, weil manche Konfigurationen nur durch persönliche Beratung bewertet werden können.

**Akzeptanztest:**
1. Bei zutreffender `PersonalConsultation`-Regel wird keine Kostenschätzung erstellt und der Lead als beratungsbedürftig markiert.
2. Bei keinem ausgewählten Baustein wird ebenfalls keine Kostenschätzung erstellt und der Lead als beratungsbedürftig markiert.

---

### BAU-09 – Artikelabgleich mit Firmendatenbank [Prio 3]

**Beschreibung:** Artikel und Preise werden regelmäßig über eine API-Schnittstelle aus der Firmendatenbank des AG übernommen. Der Zugriff auf die Firmendatenbank ist nur lesend. Protokoll und Datenformat der Firmendatenbank-API werden mit dem AG abgestimmt.

**User Story:** Ich als AG möchte, dass Artikeldaten und Preise automatisch aus meiner Firmendatenbank übernommen werden, weil die Kostenschätzung immer auf aktuellen Preisen basieren soll.

**Akzeptanztest:**
1. Die API-Schnittstelle übernimmt Artikel und Preise aus der Firmendatenbank.
2. Es finden keine Schreiboperationen auf der Firmendatenbank statt.
3. Bereits bestehende Bausteine werden mit neuen Daten aktualisiert; neue Artikel werden angelegt.

---

### BAU-11 – Bausteine aktivieren und deaktivieren [Prio 3]

**Beschreibung:** Bausteine können als aktiv oder inaktiv markiert werden. Deaktivierte Bausteine werden bei der Auswahl durch Regeln nicht berücksichtigt.

**User Story:** Ich als Administrator möchte Bausteine deaktivieren können, weil nicht mehr lieferbare Produkte nicht in Kostenschätzungen aufscheinen sollen.

**Akzeptanztest:**
1. Ein deaktivierter Baustein wird bei einem Testlauf nicht ausgewählt, auch wenn die Regelbedingungen passen.
2. Nach erneutem Aktivieren wird der Baustein wieder berücksichtigt.

---

# 4. PDF mit Kostenschätzung

Bezug: Fachkonzept „Soll-Zustand", „Sonderfälle"

---

### PDF-01 – PDF automatisch erstellen [Prio 2]

**Beschreibung:** Nach dem Absenden erstellt das Backend automatisch ein PDF mit der Kostenspanne und den gewählten Bausteinen.

**User Story:** Ich als Endkunde möchte nach dem Absenden sofort ein PDF mit meiner Kostenschätzung erhalten, weil ich die Ergebnisse in Ruhe durchsehen und aufbewahren möchte.

**Akzeptanztest:**
1. Nach erfolgreichem Absenden wird ein PDF erzeugt.
2. Das PDF enthält die Kostenspanne (von–bis) und die ausgewählten Bausteine.

---

### PDF-02 – Kostenschätzung als unverbindlich kennzeichnen [Prio 2]

**Beschreibung:** Das PDF weist die Kostenschätzung deutlich als unverbindlichen Richtwert aus, nicht als verbindliches Angebot oder Feinplanung.

**User Story:** Ich als AG möchte, dass die Kostenschätzung klar als unverbindlich gekennzeichnet ist, weil kein bindender Preis zugesagt werden soll.

**Akzeptanztest:**
1. Im PDF ist die Kostenschätzung als „unverbindlicher Richtwert" bezeichnet.
2. Es gibt keinen Hinweis auf ein verbindliches Angebot.

---

### PDF-03 – Annahmen und Hinweise im PDF [Prio 2]

**Beschreibung:** Das PDF enthält alle Annahmen (Standardwerte bei „Ich weiß nicht") und alle zutreffenden Hinweise an den Endkunden.

**User Story:** Ich als Endkunde möchte im PDF sehen, welche Annahmen getroffen wurden und welche Hinweise es gibt, weil ich die Grundlage der Schätzung verstehen möchte.

**Akzeptanztest:**
1. Für jede mit „Ich weiß nicht" beantwortete Frage wird der verwendete Standardwert als Annahme im PDF angeführt.
2. Alle zutreffenden Hinweise (ShowHint) sind im PDF aufgelistet.

---

### PDF-04 – PDF sofort herunterladen [Prio 2]

**Beschreibung:** Der Endkunde kann das PDF unmittelbar nach dem Absenden herunterladen.

**User Story:** Ich als Endkunde möchte das PDF sofort herunterladen können, weil ich nicht auf eine E-Mail warten möchte.

**Akzeptanztest:**
1. Der Download des PDFs ist unmittelbar nach dem Absenden möglich.
2. Die heruntergeladene Datei lässt sich in einem PDF-Reader öffnen.

---

### PDF-05 – Logo und Kontaktdaten im PDF [Prio 4]

**Beschreibung:** Das PDF enthält Logo und Kontaktdaten des AG.

**User Story:** Ich als AG möchte mein Logo und meine Kontaktdaten im PDF sehen, weil das PDF professionell und meinem Unternehmen zuordbar sein soll.

**Akzeptanztest:**
1. Das PDF zeigt das Logo des AG.
2. Das PDF zeigt die festgelegten Kontaktdaten des AG.

---

### PDF-06 – PDF per E-Mail senden [Prio 4]

**Beschreibung:** Das erzeugte PDF wird zusätzlich per E-Mail an die vom Endkunden angegebene Adresse versendet.

**User Story:** Ich als Endkunde möchte das PDF per E-Mail erhalten, weil ich es so auch dann noch habe, wenn ich das Browserfenster geschlossen habe.

**Akzeptanztest:**
1. Nach dem Absenden wird das PDF an die angegebene E-Mail-Adresse versendet.
2. Das PDF im E-Mail-Anhang ist identisch mit dem Download.

---

### PDF-07 – Bestätigung statt PDF bei persönlicher Beratung [Prio 3]

**Beschreibung:** Kann kein automatisches Angebot erstellt werden (`NeedsConsultation = true`), erhält der Endkunde statt des PDFs eine Bestätigung, dass sich der AG persönlich meldet.

**User Story:** Ich als Endkunde möchte bei einer nötigen persönlichen Beratung eine klare Bestätigung erhalten, weil ich wissen möchte, dass meine Anfrage angekommen ist und bearbeitet wird.

**Akzeptanztest:**
1. Bei `NeedsConsultation = true` wird kein PDF-Download angeboten.
2. Stattdessen wird eine Bestätigung angezeigt, die eine persönliche Rückmeldung des AG ankündigt.

---

# 5. Leadverwaltung

Bezug: Fachkonzept „Leadverwaltung"

---

### LEA-01 – Lead automatisch speichern [Prio 2]

**Beschreibung:** Jede erfolgreich abgeschlossene Konfiguration wird automatisch als Lead mit allen Antworten, Bausteinen, Kostenschätzung und Begründung in der Datenbank gespeichert.

**User Story:** Ich als AG möchte, dass jede abgeschlossene Konfiguration automatisch als Lead gespeichert wird, weil keine Anfrage verloren gehen darf.

**Akzeptanztest:**
1. Nach jeder erfolgreich abgeschlossenen Konfiguration existiert genau ein Lead in der Datenbank.
2. Der Lead enthält alle Antworten, Bausteine und die Kostenschätzung.
3. Doppelte Leads bei mehrfachem Klick auf „Absenden" werden verhindert.

---

### LEA-02 – Verwaltungskonsole nur nach Anmeldung [Prio 1]

**Beschreibung:** Die Verwaltungskonsole ist nur nach erfolgreicher Anmeldung erreichbar. Ohne gültige Authentifizierung werden alle Seiten und API-Anfragen abgelehnt.

**User Story:** Ich als AG möchte, dass die Verwaltungskonsole nur nach Anmeldung erreichbar ist, weil Leaddaten personenbezogene Informationen enthalten.

**Akzeptanztest:**
1. Nicht angemeldete Benutzer werden zur Anmeldeseite umgeleitet.
2. Nicht angemeldete API-Anfragen an `/api/admin`-Endpunkte werden mit HTTP 401 abgelehnt.

---

### LEA-03 – Rollenbasierter Zugriff [Prio 1]

**Beschreibung:** Der Zugriff auf Funktionen und Daten richtet sich nach der Rolle des Benutzers (Geschäftsführer, Mitarbeiter, Administrator). Berechtigungen werden serverseitig geprüft.

**User Story:** Ich als Geschäftsführer möchte, dass jeder Benutzer nur die Funktionen seiner Rolle verwenden kann, weil unkontrollierter Zugriff die Datenqualität und Sicherheit gefährdet.

**Akzeptanztest:**
1. Benutzer jeder Rolle können nur die ihrer Rolle entsprechenden Funktionen und Daten verwenden.
2. Unberechtigte API-Anfragen werden mit HTTP 403 abgelehnt.

---

### LEA-04a – Leadliste Grundansicht [Prio 2]

**Beschreibung:** Benutzer sehen alle für sie freigegebenen Leads in einer Listenansicht mit: Name, Datum, gewünschtes Heizsystem, Kostenschätzung, Status, Zuständiger. Neue Leads sind hervorgehoben.

**User Story:** Ich als Mitarbeiter möchte eine Übersicht aller Leads sehen, weil ich neue Anfragen schnell erkennen und bearbeiten möchte.

**Akzeptanztest:**
1. Die Leadliste zeigt alle freigegebenen Leads mit Name, Datum, Heizsystem, Kostenschätzung, Status und Zuständigem.
2. Neue Leads (Status „Neu") sind visuell hervorgehoben.

---

### LEA-04b – Leadliste sortieren und filtern [Prio 2]

**Beschreibung:** Die Leadliste kann nach Status, Zeitraum, Zuständigem, Heizsystem und Priorität gefiltert und sortiert werden.

**User Story:** Ich als Mitarbeiter möchte Leads filtern und sortieren können, weil ich gezielt nach bestimmten Anfragen suchen möchte.

**Akzeptanztest:**
1. Filter nach Status liefert nur Leads mit dem gewählten Status.
2. Filter nach Zeitraum liefert nur Leads im gewählten Zeitraum.
3. Filter nach Zuständigem, Heizsystem und Priorität funktioniert korrekt.
4. Sortierung funktioniert auf- und absteigend.

---

### LEA-04c – Leadliste durchsuchen [Prio 2]

**Beschreibung:** Die Leadliste kann nach Name, E-Mail oder Ort durchsucht werden.

**User Story:** Ich als Mitarbeiter möchte Leads nach Kundenname, E-Mail oder Ort suchen können, weil ich eine bestimmte Anfrage schnell finden möchte.

**Akzeptanztest:**
1. Die Suche nach einem Kundennamen liefert die erwarteten Treffer.
2. Die Suche nach einer E-Mail-Adresse liefert die erwarteten Treffer.
3. Die Suche nach einem Ort liefert die erwarteten Treffer.

---

### LEA-05 – Leadstatus mit Historie [Prio 2]

**Beschreibung:** Jeder Lead hat genau einen Status (Neu, In Bearbeitung, Kontaktiert, Angebot erstellt, Gewonnen, Verloren). Der Status kann manuell geändert werden. Jede Änderung wird mit neuem Status, Zeitpunkt und Benutzer protokolliert.

**User Story:** Ich als Mitarbeiter möchte den Status eines Leads ändern und die bisherigen Änderungen sehen können, weil ich den Bearbeitungsfortschritt nachvollziehen möchte.

**Akzeptanztest:**
1. Der Status eines Leads kann geändert werden.
2. Jede Änderung enthält den neuen Status, den Zeitpunkt und den Benutzer.
3. Die Statushistorie wird in der Detailansicht angezeigt.

---

### LEA-06 – Lead-Detailansicht [Prio 2]

**Beschreibung:** Die Detailansicht zeigt alle gespeicherten Angaben des Kunden, die ausgewählten Bausteine mit Menge und Preis, die Kostenspanne und das PDF.

**User Story:** Ich als Mitarbeiter möchte alle Details eines Leads auf einer Seite sehen, weil ich den Kunden kompetent beraten und ein passendes Angebot erstellen möchte.

**Akzeptanztest:**
1. Die Detailansicht enthält alle gespeicherten Kundenangaben.
2. Die Detailansicht zeigt die Bausteine mit Menge und Preis.
3. Das zugehörige PDF kann von der Detailansicht aus heruntergeladen werden.

---

### LEA-07 – Prioritätsvorschlag [Prio 3]

**Beschreibung:** Das System berechnet für jeden neuen Lead eine Priorität (hoch, mittel, niedrig) anhand konfigurierter Merkmale (z. B. Umsetzungszeitraum, Vollständigkeit der Angaben). Die Priorität kann von berechtigten Benutzern manuell geändert werden. Merkmale und Gewichtung werden mit dem AG festgelegt.

**User Story:** Ich als Mitarbeiter möchte auf einen Blick sehen, welche Leads besonders vielversprechend sind, weil ich diese zuerst bearbeiten möchte.

**Akzeptanztest:**
1. Für jeden neuen Lead wird eine Priorität (hoch, mittel, niedrig) berechnet.
2. Ein berechtigter Benutzer kann die Priorität manuell ändern.
3. Die Priorität ist in der Leadliste und der Detailansicht sichtbar.

---

### LEA-08 – Bestandskundenprüfung [Prio 3]

**Beschreibung:** Das System prüft beim Eingang eines Leads über die API der Firmendatenbank, ob der Kunde bereits in der Firmendatenbank vorkommt (z. B. Abgleich über E-Mail, Name, Adresse). Ein Treffer wird zusammen mit der Treffer-Sicherheit angezeigt. Der Zugriff auf die Firmendatenbank ist nur lesend.

**User Story:** Ich als Mitarbeiter möchte wissen, ob ein Lead bereits Bestandskunde ist, weil Bestandskunden bevorzugt bearbeitet werden.

**Akzeptanztest:**
1. Bei einem passenden Eintrag in der Firmendatenbank wird ein Bestandskunden-Hinweis mit Treffer-Sicherheit angezeigt.
2. Ohne Treffer ist dies ebenfalls erkennbar (kein Bestandskunde oder keine Daten verfügbar).

---

### LEA-09 – Verlustgrund bei Status „Verloren" [Prio 4]

**Beschreibung:** Beim Setzen des Status „Verloren" kann optional ein Grund erfasst werden. Der Grund wird in der Detailansicht angezeigt.

**User Story:** Ich als Geschäftsführer möchte wissen, warum ein Lead verloren ging, weil ich daraus Verbesserungen ableiten möchte.

**Akzeptanztest:**
1. Beim Status „Verloren" kann ein Verlustgrund eingegeben werden.
2. Der Verlustgrund wird in der Detailansicht angezeigt.
3. Der Status kann auch ohne Verlustgrund gesetzt werden.

---

### LEA-10 – Einfache Auswertung [Prio 4]

**Beschreibung:** Der Geschäftsführer sieht eine einfache Auswertung: Gesamtzahl der Leads, Anzahl und Anteil gewonnener und verlorener Leads.

**User Story:** Ich als Geschäftsführer möchte eine Übersicht über Erfolgsquote und Leadanzahl sehen, weil ich die Leistung des Konfigurators bewerten möchte.

**Akzeptanztest:**
1. Die Gesamtzahl der Leads wird angezeigt.
2. Anzahl und Anteil gewonnener Leads werden angezeigt.
3. Anzahl und Anteil verlorener Leads werden angezeigt.

---

### LEA-11 – Lead-Export [Prio 4]

**Beschreibung:** Berechtigte Benutzer können Leads als Datei exportieren (z. B. CSV).

**User Story:** Ich als Geschäftsführer möchte Leads exportieren können, weil ich sie in anderen Programmen weiterverarbeiten möchte.

**Akzeptanztest:**
1. Ein berechtigter Benutzer kann den Export auslösen.
2. Die exportierte Datei enthält die ausgewählten Lead-Daten in einem lesbaren Format (z. B. CSV).
3. Die Datei lässt sich in einem Tabellenkalkulationsprogramm öffnen.

---

### LEA-12 – Prioritätsgewichtung anpassbar [Prio 5]

**Beschreibung:** Ein Administrator kann die Merkmale und deren Gewichtung für die Prioritätsberechnung in der Verwaltungskonsole ändern.

**User Story:** Ich als Administrator möchte die Prioritätsberechnung anpassen können, weil sich die Bewertungskriterien mit der Erfahrung ändern.

**Akzeptanztest:**
1. Ein Administrator kann Prioritätsmerkmale und deren Gewichtung ändern und speichern.
2. Die neue Gewichtung wirkt sich auf die nächste Prioritätsberechnung aus.

---

### LEA-13 – Nachvollziehbare Begründung in der Detailansicht [Prio 3]

**Beschreibung:** Die Detailansicht zeigt: die Versionsnummer des Fragenkatalogs, alle Fragen dieser Version (jeweils gekennzeichnet als beantwortet oder nicht eingeblendet), alle Antworten (Annahmen bei „Ich weiß nicht" gekennzeichnet) und die Begründung: jede zutreffende Regel mit Bedingung im Klartext, den maßgeblichen Antworten und dem Ergebnis (Baustein/Menge, Hinweis oder persönliche Beratung).

**User Story:** Ich als Mitarbeiter möchte die Begründung der Kostenschätzung nachvollziehen können, weil ich dem Kunden erklären können muss, wie die Schätzung zustande kam.

**Akzeptanztest:**
1. Die Versionsnummer des Fragenkatalogs wird angezeigt.
2. Alle Fragen der Version sind aufgelistet, jeweils als beantwortet oder nicht eingeblendet gekennzeichnet.
3. Antworten werden angezeigt; Annahmen bei „Ich weiß nicht" sind markiert.
4. Jede zutreffende Regel wird mit Bedingung im Klartext, den maßgeblichen Antworten und dem Ergebnis dargestellt.
5. Nach einer Regeländerung in einer neuen Version bleibt die Anzeige des alten Leads unverändert.

---

### LEA-14 – Zuständigen Benutzer zuweisen [Prio 3]

**Beschreibung:** Jedem Lead kann ein Benutzer als Zuständiger zugewiesen werden. Die Zuweisung ist änderbar und wird in Leadliste und Detailansicht angezeigt.

**User Story:** Ich als Geschäftsführer möchte Leads einem Mitarbeiter zuweisen, weil klare Zuständigkeiten verhindern, dass Anfragen liegenbleiben.

**Akzeptanztest:**
1. Ein berechtigter Benutzer kann einem Lead einen Zuständigen zuweisen.
2. Der Zuständige kann geändert werden.
3. Der Zuständige wird in Leadliste und Detailansicht angezeigt.

---

# 6. Benachrichtigungssystem

Bezug: Fachkonzept „Benachrichtigungssystem"

---

### BEN-01 – E-Mail-Benachrichtigung an Benutzer [Prio 3]

**Beschreibung:** Bei jedem neuen Lead werden alle Benutzer mit aktivierter Benachrichtigung per E-Mail informiert. Die E-Mail enthält nur einen Hinweis auf den neuen Lead und einen Link zur Detailansicht, keine personenbezogenen Daten des Endkunden.

**User Story:** Ich als Mitarbeiter möchte per E-Mail über neue Leads informiert werden, weil ich schnell auf Anfragen reagieren möchte.

**Akzeptanztest:**
1. Bei einem neuen Lead erhalten alle Benutzer mit aktivierter Benachrichtigung eine E-Mail.
2. Die E-Mail enthält einen Hinweis und einen Link zum Lead.
3. Die E-Mail enthält keine personenbezogenen Daten des Endkunden.

---

### BEN-02 – Automatischer Versand ohne Verzögerung [Prio 3]

**Beschreibung:** Die Benachrichtigung wird automatisch nach Abschluss der Konfiguration ausgelöst, ohne manuelle Aktion.

**User Story:** Ich als AG möchte sofort informiert werden, weil schnelle Reaktion auf Anfragen den Geschäftserfolg erhöht.

**Akzeptanztest:**
1. Die Benachrichtigung wird nach Abschluss der Konfiguration automatisch ausgelöst.
2. Der Versand startet ohne manuelle Aktion.

---

### BEN-03 – Lead wird auch bei Versandproblem gespeichert [Prio 2]

**Beschreibung:** Ein Lead wird in jedem Fall gespeichert, auch wenn die Benachrichtigung fehlschlägt. Fehlgeschlagene Versuche werden automatisch wiederholt und der Fehler wird protokolliert.

**User Story:** Ich als AG möchte, dass kein Lead verloren geht, weil ein E-Mail-Server vorübergehend nicht erreichbar ist.

**Akzeptanztest:**
1. Bei simuliertem E-Mail-Ausfall bleibt der Lead vollständig gespeichert.
2. Der fehlgeschlagene Versand wird automatisch wiederholt.
3. Der Fehler wird in einem Log protokolliert.

---

### BEN-04 – Benachrichtigungsstatus sichtbar [Prio 4]

**Beschreibung:** In der Lead-Detailansicht ist der Benachrichtigungsstatus sichtbar: wann und über welchen Kanal die Benutzer informiert wurden, oder ob der Versand fehlgeschlagen ist.

**User Story:** Ich als Mitarbeiter möchte den Benachrichtigungsstatus eines Leads sehen, weil ich wissen möchte, ob die Kollegen bereits informiert wurden.

**Akzeptanztest:**
1. Beim Lead ist erkennbar, ob die Benachrichtigung gesendet oder fehlgeschlagen ist.
2. Bei gesendeter Benachrichtigung ist der Zeitpunkt und Kanal sichtbar.

---

### BEN-05 – Dringende Leads hervorheben [Prio 4]

**Beschreibung:** Bei Leads mit hoher Priorität wird die Benachrichtigung mit einer Dringlichkeitskennzeichnung versehen.

**User Story:** Ich als Mitarbeiter möchte bei dringenden Leads eine auffällige Benachrichtigung erhalten, weil ich diese bevorzugt bearbeiten soll.

**Akzeptanztest:**
1. Bei einem Lead mit Priorität „hoch" enthält die Benachrichtigung eine eindeutige Dringlichkeitskennzeichnung.
2. Bei einem Lead mit Priorität „mittel" oder „niedrig" fehlt die Dringlichkeitskennzeichnung.

---

### BEN-06 – Administrator bei Erstellungsfehler informieren [Prio 3]

**Beschreibung:** Wenn die PDF- oder Angebotserstellung fehlschlägt, wird der Administrator benachrichtigt.

**User Story:** Ich als Administrator möchte über Fehler bei der PDF-Erstellung informiert werden, weil ich den Fehler beheben und den Kunden ggf. manuell bedienen muss.

**Akzeptanztest:**
1. Bei fehlgeschlagener PDF-Erstellung erhält der Administrator eine Meldung.
2. Bei fehlgeschlagener Angebotserstellung erhält der Administrator eine Meldung.

---

### BEN-07 – Erweiterbar um weitere Kanäle [Prio 5]

**Beschreibung:** Das Benachrichtigungssystem ist so aufgebaut, dass weitere Kanäle (Push, SMS, WhatsApp) ohne Umbau der bestehenden Leadabläufe ergänzt werden können (z. B. durch eine gemeinsame Schnittstelle für Benachrichtigungskanäle).

**User Story:** Ich als AG möchte, dass später weitere Benachrichtigungskanäle ergänzt werden können, weil E-Mail allein nicht immer rechtzeitig gelesen wird.

**Akzeptanztest:**
1. Ein zusätzlicher Benachrichtigungskanal kann über eine klar abgegrenzte Schnittstelle ergänzt werden.
2. Die bestehenden Leadabläufe müssen dafür nicht umgebaut werden.

---

### BEN-08 – Benutzer wählt Benachrichtigungskanäle [Prio 5]

**Beschreibung:** Jeder Benutzer kann in der Verwaltungskonsole einstellen, über welche Kanäle und bei welchen Ereignissen er benachrichtigt werden möchte.

**User Story:** Ich als Mitarbeiter möchte selbst wählen, wie ich benachrichtigt werde, weil nicht jeder den gleichen Kanal bevorzugt.

**Akzeptanztest:**
1. Ein Benutzer kann seine gewünschten Ereignisse und Benachrichtigungskanäle speichern.
2. Nur die gespeicherten Einstellungen werden bei der Benachrichtigung berücksichtigt.

---

### BEN-09 – Erinnerung bei unbearbeiteten Leads [Prio 5]

**Beschreibung:** Das System sendet eine Erinnerung, wenn ein Lead nach einer konfigurierbaren Zeitspanne noch nicht bearbeitet wurde (Status noch „Neu").

**User Story:** Ich als AG möchte an liegengebliebene Leads erinnert werden, weil jede Anfrage zeitnah bearbeitet werden soll.

**Akzeptanztest:**
1. Für einen Lead, der die konfigurierte Zeitspanne unbearbeitet überschreitet, wird eine Erinnerung ausgelöst.
2. Die Erinnerung geht an den festgelegten Empfänger.

---

### BEN-10 – Zweiter Kanal neben E-Mail [Prio 5]

**Beschreibung:** Neben E-Mail wird mindestens ein weiterer Benachrichtigungskanal (Push, SMS oder WhatsApp) unterstützt.

**User Story:** Ich als AG möchte neben E-Mail einen schnelleren Kanal nutzen, weil E-Mails manchmal zu spät gelesen werden.

**Akzeptanztest:**
1. Ein konfigurierter zusätzlicher Kanal neben E-Mail ist im System verfügbar.
2. Eine Testbenachrichtigung über den zusätzlichen Kanal wird erfolgreich zugestellt.

---

# Nicht-funktionale Anforderungen
Jede Anforderung hat Akzeptanzkriterien, anhand derer überprüft wird, ob sie erfüllt ist.

## 7. Benutzbarkeit
| Nr. | Anforderung | Akzeptanzkriterien | Prio |
| --- | ----------- | ------------------- | ---- |
| BENUTZ-01 | Die Web-App funktioniert auf Smartphone, Tablet und Laptop. | Alle Seiten sind bei 360 px, 768 px und 1366 px Breite ohne waagrechtes Scrollen bedienbar; getestet in aktuellem Chrome, Firefox, Safari und Edge. | 2 |
| BENUTZ-02 | Der Konfigurator ist ein intuitiver Schritt-für-Schritt-Assistent. | 3 Testpersonen ohne Vorwissen schließen den Konfigurator ohne Hilfe ab; Ziel unter 10 Minuten. | 2 |
| BENUTZ-03 | Alle Texte für Endkunden sind auf Deutsch und ohne Fachbegriffe bzw. mit Erklärung. | Review der Texte durch den AG. | 3 |

## 8. Leistung
| Nr. | Anforderung | Akzeptanzkriterien | Prio |
| --- | ----------- | ------------------- | ---- |
| LEIST-02 | Die Kostenschätzung wird ohne spürbare Verzögerung berechnet. | Berechnung inkl. Antwort des Backends in unter 2 Sekunden; PDF-Erstellung in unter 5 Sekunden. | 2 |
| LEIST-01 | Seitenwechsel innerhalb des Konfigurators laden schnell. | Wechsel zur nächsten sichtbaren Seite in unter 1 Sekunde (gemessen im Browser, normale Breitbandverbindung). | 3 |
| LEIST-03 | Die Benachrichtigung erreicht die Empfänger zeitnah. | E-Mail wird innerhalb von 1 Minute nach dem Absenden an die vorgesehenen Empfänger verschickt. | 4 |

## 9. Sicherheit und Datenschutz
| Nr. | Anforderung | Akzeptanzkriterien | Prio |
| --- | ----------- | ------------------- | ---- |
| SICH-01 | Personenbezogene Daten werden verschlüsselt in der Datenbank gespeichert. | Datenbank bzw. betroffene Spalten sind verschlüsselt; Klartext ist ohne Schlüssel nicht lesbar. | 1 |
| SICH-02 | Die gesamte Kommunikation läuft verschlüsselt. | Nur HTTPS; Aufrufe über HTTP werden auf HTTPS umgeleitet. | 1 |
| SICH-03 | Passwörter der Benutzer werden nur gehasht gespeichert; die Anmeldung erfolgt über JWT. | Code-Review; kein Passwort im Klartext in der Datenbank. | 1 |
| SICH-04 | Das System ist gegen SQL-Injection und XSS geschützt. | Datenbankzugriff nur über Entity Framework Core; Texteingaben werden im Backend bereinigt; Test mit typischen Angriffseingaben. | 1 |
| SICH-05 | Die Verarbeitung entspricht der DSGVO. | Zustimmung zum Datenschutz wird mit Zeitpunkt gespeichert; Leads können auf Wunsch gelöscht werden; Testdaten sind anonymisiert. | 1 |
| SICH-06 | Logdateien enthalten keine echten Kundendaten. | Review der Logs nach einem Testdurchlauf. | 2 |

## 10. Zuverlässigkeit und Wartbarkeit
| Nr. | Anforderung | Akzeptanzkriterien | Prio |
| --- | ----------- | ------------------- | ---- |
| WART-01 | Die Datenbank wird täglich automatisch gesichert. | Täglicher verschlüsselter SQL-Dump auf einem separaten Speichermedium des AG; Wiederherstellung einmal erfolgreich getestet. | 2 |
| WART-03 | Der Code ist automatisch getestet. | Unit-, Integrations- und End-to-End-Tests laufen in der CI/CD-Pipeline bei jedem Merge auf main. | 3 |
| WART-02 | Fragen, Bausteine und Regeln sind ohne Änderung am Programmcode erweiterbar. | Eine neue Frage und ein neuer Baustein werden über die Verwaltungskonsole angelegt und funktionieren ohne neues Deployment. | 4 |

# Mögliche Erweiterungen
Diese Anforderungen werden in der ersten Version nicht umgesetzt.

## 11. Bausteine und Kostenschätzung
| Nr. | Anforderung | Akzeptanzkriterien | Prio |
| --- | ----------- | ------------------- | ---- |
| BAU-13 | Die Menge eines Bausteins kann aus der Antwort auf eine Zahlfrage übernommen werden (z. B. eine Heizkreisgruppe je Heizkreis). | Für eine Regel mit Menge aus Antwort wird der Baustein mit der Menge aufgenommen, die der Endkunde bei der zugehörigen Frage angegeben hat. | 5 |
| BAU-12 | Ein Baustein hat zusätzlich die Merkmale Kategorie, Technologie, Heizleistung, Eignung und Hersteller/Modell. | Für jeden Baustein können die fünf zusätzlichen Merkmale gespeichert und wieder ausgelesen werden. | 5 |
| BAU-01 | Das System schätzt den Wärmebedarf aus dem bekannten Verbrauch oder, wenn dieser fehlt, aus Fläche und Gebäudezustand. | Bei vorhandenem Verbrauch wird dieser für die Bedarfsschätzung verwendet; fehlt er, erfolgt die Schätzung anhand von Fläche und Gebäudezustand. | 5 |
| BAU-02 | Das System wählt genau einen Wärmeerzeuger der gewünschten Technologie, dessen Eignungsbereich zum Wärmebedarf passt. Hat der Endkunde beim gewünschten Heizsystem „Ich weiß nicht" angegeben, wählen Regeln den Wärmeerzeuger. | Für einen Testfall mit passendem Baustein wird genau ein Wärmeerzeuger der gewünschten Technologie und mit passendem Eignungsbereich ausgewählt; bei „Ich weiß nicht" wird der Wärmeerzeuger der zutreffenden Regel ausgewählt. | 5 |
| BAU-07 | Bei technisch nur bedingt passenden Kombinationen wird ein Hinweis „Prüfung vor Ort nötig" gespeichert. | Bei einer als bedingt passend definierten Kombination wird der Hinweis „Prüfung vor Ort nötig" gespeichert und ausgegeben. | 5 |
| BAU-10 | Der Administrator pflegt Leistung und Eignung der Bausteine in der Verwaltungskonsole, ohne Programmierung; Regeln werden laut FRG-07 bis FRG-12 gepflegt. | Ein Administrator kann Leistung und Eignung ändern; die nächste Berechnung berücksichtigt die Änderungen ohne Codeänderung. | 5 |

## 12. Energiespar-Einschätzung
Bezug: Meeting 19.10.2026 („automatische Energieberatung mit aktuellen Tagespreisen"). **Noch nicht im Fachkonzept beschrieben**, Kapitel muss ergänzt werden. Berechnungsformeln, Wirkungsgrade je Technologie und Richtwerte für die Verbrauchsschätzung müssen vom AG freigegeben werden.

| Nr. | Anforderung | Akzeptanzkriterien | Prio |
| --- | ----------- | ------------------- | ---- |
| ENS-01 | Der Administrator kann Energiepreise je Energieträger (Heizöl, Gas, Strom, Pellets, Holz) in der Verwaltungskonsole pflegen. | Ein Administrator kann Preise für jeden Energieträger ändern und speichern; die Berechnung verwendet die gespeicherten Werte. | 4 |
| ENS-02 | Das PDF enthält die geschätzten jährlichen Energiekosten der neuen Heizung. | Das PDF weist die geschätzten jährlichen Energiekosten der neuen Heizung als unverbindliche Schätzung aus. | 4 |
| ENS-03 | Bei bekanntem bisherigen Verbrauch werden die jährlichen Energiekosten der alten und der neuen Heizung verglichen und die jährliche Ersparnis ausgewiesen. | Bei vorhandenem Altverbrauch enthält die Ausgabe die jährlichen Kosten der alten und der neuen Heizung sowie die Ersparnis in vergleichbarer Form. | 4 |
| ENS-04 | Bei unbekanntem bisherigen Verbrauch schätzt das System den Verbrauch anhand von Wohnfläche und Gebäudezustand; die Schätzung wird als Annahme gekennzeichnet. | Bei „Ich weiß nicht" beim Verbrauch wird die Schätzung aus Gebäudedaten herangezogen und als Annahme im PDF ausgewiesen; ohne ausreichende Gebäudedaten entfällt die Schätzung. | 4 |
| ENS-05 | Das System berechnet die voraussichtliche Amortisationszeit: Investitionskosten (Kostenspanne) geteilt durch jährliche Ersparnis. | Bei vorhandener Kostenspanne und jährlicher Ersparnis wird die Amortisationszeit in Jahren angezeigt (Unter- und Obergrenze); ergibt sich keine Ersparnis, erscheint ein entsprechender Hinweis. | 4 |
| ENS-06 | Das PDF enthält einen Abschnitt „Energiespar-Einschätzung" mit Energiekosten, Vergleich, Ersparnis, Amortisationszeit und verwendeten Annahmen, sofern berechenbar. | Das PDF enthält den Abschnitt mit allen berechenbaren Werten und den verwendeten Annahmen; alle Werte sind als unverbindlich gekennzeichnet. | 4 |
| ENS-07 | Energiepreise werden täglich automatisch aus einer öffentlichen Quelle übernommen; bei Ausfall wird der letzte bekannte Preis verwendet. | Bei erfolgreichem Abruf werden Preise aktualisiert; bei simuliertem Quellenausfall bleiben die zuletzt gespeicherten Preise in Verwendung. | 5 |
