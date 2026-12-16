# Packages: Heizungskonfigurator

Version: 0.1.0
Datum: 09.12.2026
Grundlage: `Anforderungen.md` v0.7.0

Jedes Package ist technologieübergreifend (Frontend + Backend). 4 Teammitglieder × 3 Packages = 12 Packages.

## Abhängigkeiten

```
P9 (Auth + Lead-Modell) ──► P10, P11, P12
P1 (Datenmodell Katalog) ──► P2, P3, P4
P5 (Regeln) ──► P6, P7
P7 (Kostenschätzung) ──► P8 (PDF)
```

---

## Package 1 – Konfigurator-Grundgerüst

| | |
|---|---|
| **Anforderungen** | KON-01, KON-02, KON-03, KON-11, KON-12 |
| **Frontend** | Der Wizard gruppiert sichtbare Fragen nach `PageNumber` und zeigt sie in der Reihenfolge von `Position` an. „Zurück“ und „Weiter“ überspringen leere Seiten. Die Fortschrittsanzeige zählt nur sichtbare Seiten. Der Wizard zeigt je nach Antworttyp Auswahlkacheln, ein Zahlenfeld oder Ja/Nein an und bietet aufklappbare Hilfetexte. |
| **Backend** | Datenmodell (CatalogVersion, Question, AnswerOption). `GET /api/catalog/current` liefert zu jeder Frage die Position im Katalog (`Position`) und die Seitennummer (`PageNumber`). |

---

## Package 2 – Fragenlogik im Konfigurator

| | |
|---|---|
| **Anforderungen** | KON-04, KON-05, KON-07, KON-13 |
| **Frontend** | Nach jeder Antwort die `ShowQuestion`- und `ShowHint`-Regeln auswerten, Folgefragen auch auf derselben Seite sofort ein- oder ausblenden und die sichtbaren Fragen für den Wizard aktualisieren. „Ich weiß nicht“ anbieten, wo erlaubt. Antworten im SessionStorage speichern und beim Neuladen an der zuletzt beantworteten Frage fortsetzen. |
| **Backend** | Dieselbe Auswertungslogik in C# (serverseitige Prüfung beim Absenden), gemeinsame Testfälle für FE/BE-Parität |

---

## Package 3 – Absenden und Schutz

| | |
|---|---|
| **Anforderungen** | KON-06, KON-08, KON-09, KON-10, KON-14, KON-15 |
| **Frontend** | Eingabevalidierung (Pflichtfelder, Zahlenbereiche, E-Mail), Kontaktdatenformular, Datenschutz-Checkbox, reCAPTCHA-Widget, Datei-Upload, Bemerkungsfeld |
| **Backend** | `POST /api/configurations` (serverseitige Validierung), Rate-Limiting-Middleware, reCAPTCHA-Verifikation, Datei-Upload-Endpoint |

---

## Package 4 – Fragenverwaltung

| | |
|---|---|
| **Anforderungen** | FRG-01, FRG-03a, FRG-03b, FRG-03c, FRG-03d, FRG-03e, FRG-04a, FRG-04b, FRG-04c, FRG-05, FRG-06 |
| **Frontend** | Fragen-Editor (Anlegen/Bearbeiten/Löschen), typspezifische Formularfelder (Auswahl: Optionsliste, Zahl: Einheit/Min/Max), Drag-and-Drop für die Reihenfolge, Seitenzuordnung je Frage, Hilfetext- und Standardwert-Felder |
| **Backend** | Fragen-CRUD-API mit Speicherung von `Position` und `PageNumber` im Entwurf, Rollenprüfung (Admin/GF schreiben, Mitarbeiter nur lesen), Key-Eindeutigkeit |

---

## Package 5 – Regelverwaltung

| | |
|---|---|
| **Anforderungen** | FRG-07a, FRG-07b, FRG-07c, FRG-07d, FRG-07e, FRG-08 |
| **Frontend** | Regel-Editor: Bedingungsgruppen-Builder (UND/ODER), Operator-Auswahl passend zum Antworttyp, Aktionstyp-Auswahl (Baustein, Folgefrage, Hinweis, Beratung), Aktivieren/Deaktivieren |
| **Backend** | Regel-CRUD-API (Rule, Condition), Operator-Validierung gegen Antworttyp |

---

## Package 6 – Entwurf, Prüfung und Veröffentlichung

| | |
|---|---|
| **Anforderungen** | FRG-09, FRG-10a, FRG-10b, FRG-10c, FRG-10d, FRG-10e, FRG-11, FRG-12, FRG-13 |
| **Frontend** | Entwurfs-Ansicht, Validierungsergebnisse mit Fehlermeldungen, Testmodus-UI (Beispielantworten eingeben, Ergebnis anzeigen), Veröffentlichen-Dialog mit Kommentar, Versionshistorie, Wiederherstellen |
| **Backend** | Entwurfsmechanismus (Draft kopieren/bearbeiten), Validierungsservice (FRG-10a bis FRG-10e), Test-Endpoint, Publish-Endpoint (Transaktion, Versionsnummer), Änderungsliste berechnen, Wiederherstellen. Vor der Veröffentlichung prüft der Validierungsservice die Seitenfolge nach `Position`. Sinkt `PageNumber`, meldet er die betroffene Frage und blockiert die Veröffentlichung. |

---

## Package 7 – Bausteine und Kostenschätzung

| | |
|---|---|
| **Anforderungen** | BAU-08, BAU-03, BAU-04, BAU-05, BAU-06, BAU-09, BAU-11 |
| **Frontend** | Baustein-Liste in Verwaltung, Aktivieren/Deaktivieren, Sync-Status anzeigen |
| **Backend** | Baustein-Datenmodell, Regelauswertung (AddComponentFixed, Mengenaddition), Kostenspanne-Berechnung, Standardwert-Einsetzung, NeedsConsultation-Logik, API-Sync mit Firmendatenbank |

---

## Package 8 – PDF-Erstellung

| | |
|---|---|
| **Anforderungen** | PDF-01, PDF-02, PDF-03, PDF-04, PDF-05, PDF-06, PDF-07 |
| **Frontend** | Download-Button nach Absenden, Bestätigungsseite bei persönlicher Beratung |
| **Backend** | PDF-Generierung (Kostenspanne, Bausteine, Annahmen, Hinweise, „unverbindlicher Richtwert", Logo/Kontaktdaten), PDF per E-Mail senden, Fallback bei NeedsConsultation |

---

## Package 9 – Authentifizierung und Lead-Speicherung

| | |
|---|---|
| **Anforderungen** | LEA-01, LEA-02, LEA-03, FRG-02 |
| **Frontend** | Login-Seite, Auth-Guards, rollenbasierte UI-Steuerung |
| **Backend** | JWT-Authentifizierung, Rollen-Middleware (GF/Mitarbeiter/Admin), Lead-Datenmodell (Lead, LeadAnswer, LeadRuleHit, LeadComponent), Lead-Erstellung in Transaktion, Versionsverweis |

---

## Package 10 – Leadliste und Lead-Bearbeitung

| | |
|---|---|
| **Anforderungen** | LEA-04a, LEA-04b, LEA-04c, LEA-05, LEA-14, LEA-09 |
| **Frontend** | Leadliste mit Tabelle, Sortier-/Filter-Controls (Status, Zeitraum, Zuständiger, Heizsystem, Priorität), Suchfeld, Status-Dropdown mit Historie, Zuständiger-Auswahl, Verlustgrund-Dialog |
| **Backend** | Lead-Liste-API (Pagination, Sortierung, Filter, Suche), Status-Änderung mit Historisierung, Zuweisungs-API |

---

## Package 11 – Lead-Detailansicht und Auswertung

| | |
|---|---|
| **Anforderungen** | LEA-06, LEA-13, LEA-07, LEA-08, LEA-10, LEA-11, LEA-12 |
| **Frontend** | Detail-Seite (Kundendaten, Bausteine, PDF, Versionsnummer, Fragen/Antworten, Regelbegründung), Prioritäts-Badge, Bestandskunden-Hinweis, Auswertungs-Dashboard, Export-Button |
| **Backend** | Detail-API mit Begründungsgenerierung (Regeln im Klartext), Prioritätsberechnung, Bestandskunden-Abgleich über Firmendatenbank-API, Auswertungs-Endpoint, CSV-Export |

---

## Package 12 – Benachrichtigungssystem

| | |
|---|---|
| **Anforderungen** | BEN-01, BEN-02, BEN-03, BEN-04, BEN-05, BEN-06, BEN-07, BEN-08, BEN-09, BEN-10 |
| **Frontend** | Benachrichtigungs-Einstellungen pro Benutzer (Kanäle, Ereignisse), Benachrichtigungsstatus in Lead-Ansicht |
| **Backend** | E-Mail-Service, Retry-Mechanismus mit Protokollierung, Kanal-Architektur (erweiterbar), Dringlichkeitskennzeichnung, Fehlerbenachrichtigung an Admin, Erinnerungs-Scheduler, zweiter Kanal |
