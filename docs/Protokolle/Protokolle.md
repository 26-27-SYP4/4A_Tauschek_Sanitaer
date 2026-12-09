# Protokolle

## 07.10.2026

### 1. Diskussion mit Prof. Hainbucher 07.10.26

#### Steckbrief: 
- Firmen-Dimension hinzufügen (Mitarbeiter-Zahl)
- Komma & und rausstreichen
- NFA: überarbeiten

#### Generell:
- Benutzeroberfläche, wo man die Leads verwalten kann über unsere DB
- kleine Projekte erstellen mit neuer Technologie
- Nachfragen aufschreiben

#### Bis zum nächsten Mal:
- NFA: überarbeiten (spezifizieren)
- Risikodokument erstellen (Tasks für Risikominimierung erstellen)
- Fachkonzept überarbeiten mit Parametern des Heizungskonfigurators inkl. Beispielen
- Solution-Design erstellen
- Dokument „Diskussion mit KI“ überarbeiten

## 19.10.2026

### Meeting 19.10.26

### Dateien
- `../Anforderungen.md` durchgehen
- `../Fachliches_Konzept.md` besprechen
- `Naechste_Schritte.md` durchgehen (Datei im Projektbestand nicht vorhanden; Ablage bzw. Ersatz klären).

### Fragen
- Welche genaue Formel oder Logik steckt hinter der Preisberechnung für die Kostenschätzung?
- Können Sie uns 2-3 konkrete Fallbeispiele durchrechnen (z. B. typisches Einfamilienhaus vs. Altbau), damit wir die Parameter validieren können?
- Wie sollen die Informationen in der Verwaltungssoftware angezeigt werden?

### Gewonnene Infos
Auf der Website soll es einen Heizungskonfigurator geben zur Kesselauswahl, mit ein paar Fragen (Fragen werden von Herrn Tauschek zur Verfügung gestellt). E-Mail soll zur Verständigung an die Firma gehen, Kunde xy hat angefragt...
- 1.Datenbank = Kundenanfrage
- 2.Datenbank aus Bausteinen: z. B.: Pelletsheizung, Pufferspeicher usw... 
- 3.Zugriff auf Firmendatenbank
Bausteine zusammenzählen und Angebot generieren. Grobes Angebot in Kürze an Kunden geschickt mit den verschiedenen Bausteinen
Man möchte vorsortieren, welcher Kunde am Ende wirkliches Interesse hat.

Müssen schauen, ob es getestet und sicher ist, wenn mit KI gearbeitet wird.
Website soll flexibel sein, leicht erweiterbar sein
Fragen sollen auf einer Konfigurationsbasis erstellt/bearbeitet werden, um auch zukünftig eventuell Fragen hinzufügen zu können
Daten von Firmendatenbank exportieren auf eigene Datenbank, Bausteine sollen automatisch zusammengeführt werden.
Kunde möchte eine Verwaltungskonsole sehen können im Hintergrund,
möchte auch benachrichtigt werden nachdem der Lead den Heizungskonfigurator benutzt hat.

Wenn Kunde die Daten eingibt, wissen wir, was der Kunde angibt, wissen aber noch nicht welche Bausteine wir brauchen.
Unterschiedliche Rollen, Status für die Leads, eigene UI für die Verwaltung der Leads
Automatische Energieberatung mit aktuellen Tagespreisen soll zum groben Angebot mitgeschickt werden, 
Kunde bekommt das grobe Angebot via PDF
Bei Testdaten schauen, dass es anonymisierte Daten sind.
Sehen können, ob ein Kunde bereits ein bestehender Kunde ist.

#### Nächster Schritt:
- Alles, was wir neu erfahren haben in ein Fachkonzept fassen
- Ist-Zustand, Kunde macht alles manuell, ist im Grunde eine Digitalisierung
- Fachkonzept mal von der KI erstellen lassen und das dann genauer überarbeiten

## 21.10.2026

Große Issues in kleinere Teile runterbrechen, 1 Teil für eine Person
Anforderungen aus Fachkonzept beziehen mit KI
Schritt für Schritt mit KI durchgehen
Priorität 1 Abstimmung mit Kunden

### Im Fachkonzept 
- 1a; Fragenkatalog => Projekteinschätzung bzw. nur Kriterien -> Lead
    - Fragen-Konfigurator
- 1b; Bausteine (z.B. Wärmepumpe)
- Geschäftsprozess (liegt darüber) als eigenes Issue
- 2; Leadverwaltung
- Benachrichtigungssystem => <span style="color: red;">verschiedene Umsetzung (Mail, WhatsApp, SMS, Push-Benachrichtigung von Progressive Web Apps)</span>
- 

### Heizungskonfigurator Fragenkatalog
- sich etwas überlegen für die Auswahl "sonstiges"
- angeben ob es schon eine Heizung gibt (Neubau, Sanierung mit neuer Heizung, Sanierung ohne Heizung)
- Beim thermischen Zustand Option „Ich weiß nicht“
- Vorlauftemperatur weiß nicht jeder
- Detailfragesystem

### Bausteine
- Führen kombiniert mit den Kriterien zum Angebot (standardisiert)

## 11.11.2026

### Überlegung:
2 Repos (Konfigurator, Lead-Verwaltung)
### Momentan von 1. Repo ausgehen
Als erstes APIs definieren
Datenbanken? (ERD erstellen)
Funktionsfähige Test-Infrastruktur aufbauen (Deployen lassen)

### Muss:
FK inkl. Prozess
Anforderungen Backlog genug für 3 Sprints mit Akzeptanzkriterien
Priorisierungsliste womit wir anfangen

### Entscheidung
1 Repo mit den Ordnern Backend, Verwaltungsapp und Heizungskonfigurator


## 02.12.2026

### Besprechung 02.12.26

#### Product Backlog & Sprints:
- Nur im Product Backlog Issues, die nicht zu einem Sprint zugeordnet sind. Alle anderen müssen zugeordnet sein!
- Falls Issue noch nicht fertig ist vorm Sprint => direkt in den nächsten Sprint verschieben.
- Ca. 3-4 Issues pro Sprint erledigen

#### Issues & User Stories:
- Arbeit dann in User Stories einteilen (Jeder soll überall arbeiten (Frontend & Backend))
- Sobald uns eine User Story einfällt, sofort ins Backlog eintragen.
- Für jedes funktionale Issue für Kunden gibt es eine User Story
- Bei Issues Beschreibung hinzufügen

#### Technik:
- Issue zur Diskussion wegen 2 Datenbanken erstellen (Akzeptanzkriterium)
- - Nochmal wegen getrennte Frontends & Backend diskutieren
- Sollen mit Code-First arbeiten

### Besprechung nach dem Metting:
- Wir machen nur eine Datenbank, ein Backend und zwei Frontends(Konfigurator, Verwaltungsapp) 
- Wir machen nur 1 Repo, weil es weniger Aufwand zum deployen ist.

## 09.12.2026
Anforderung offene Fragen klären und v2

Packages aufteilen und übergreifend auf alle Architekturen

Issue -> P1 arbeiten

2 packete überarbeiten
1 anfangen programmieren

