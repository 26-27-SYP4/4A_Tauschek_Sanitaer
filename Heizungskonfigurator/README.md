# Heizungskonfigurator – EF Core Code First

## Projektstruktur

- `Heizungskonfigurator`: ausführbares Konsolenprojekt zum Testen des DbContext.
- `HeizungskonfiguratorDb`: Class Library mit Entity-Klassen und DbContext.
- `Heizungskonfigurator/appsettings.json`: ConnectionString zur Oracle-Datenbank.

## ConnectionString

In `Heizungskonfigurator/appsettings.json` den Platzhalter ersetzen:

```json
{
  "ConnectionStrings": {
    "HeizungskonfiguratorOracle": "User Id=DEIN_BENUTZER;Password=DEIN_PASSWORT;Data Source=localhost:1521/DEIN_SERVICE_NAME"
  }
}
```

`DEIN_BENUTZER`, `DEIN_PASSWORT` und `DEIN_SERVICE_NAME` müssen zu deiner Oracle-Installation passen. Beispiele für mögliche Service-Namen sind `FREEPDB1` (Oracle Database Free) oder `XEPDB1` (Oracle XE); verwende nur den tatsächlich eingerichteten Namen.

## EF Core Code First

Der DbContext besitzt – wie in der HTL-Theoriefolie –

- einen parameterlosen Konstruktor,
- einen Konstruktor mit `DbContextOptions<HeizungskonfiguratorContext>`,
- `OnConfiguring` als Fallback, falls keine Optionen übergeben wurden.

Eine separate DbContext-Factory ist nicht erforderlich. EF Core kann für die Entwurfszeit den parameterlosen Konstruktor und `OnConfiguring` verwenden.

Pakete wiederherstellen und Migration erzeugen:

```powershell
dotnet restore
dotnet tool install --global dotnet-ef --version 10.0.0
dotnet ef migrations add InitialCreate --project HeizungskonfiguratorDb --startup-project Heizungskonfigurator
dotnet ef database update --project HeizungskonfiguratorDb --startup-project Heizungskonfigurator
```

Die Migration wird im Datenbankprojekt erstellt. `database update` legt die Tabellen in der Oracle-Datenbank an bzw. aktualisiert sie.

## Hinweise

- Die Datenbank selbst muss als Oracle-Datenbank bereits installiert und erreichbar sein.
- Die Migrationen sind in diesem ZIP noch nicht generiert.
- Es wurden keine Stammdaten erfunden oder eingefügt.
- Die REST-API, Authentifizierung, Rollen und die fachliche Konfiguratorlogik sind noch nicht implementiert.


## DbContext-Konstruktor
Der DbContext besitzt sowohl einen öffentlichen parameterlosen Konstruktor als auch den Konstruktor mit `DbContextOptions<HeizungskonfiguratorContext>`. Beim parameterlosen Aufruf `new HeizungskonfiguratorContext()` lädt `OnConfiguring()` den ConnectionString aus `Heizungskonfigurator/appsettings.json`. Falls die IDE weiterhin den Fehler meldet, Solution neu laden und `Clean`/`Rebuild` ausführen sowie prüfen, ob `Program.cs` tatsächlich das Projekt `HeizungskonfiguratorDb` referenziert.

## Oracle-Verbindung
SQL Developer für VS Code ist nur ein Client. Für eine Verbindung wird eine erreichbare Oracle-Datenbank benötigt. Hostname/IP, Port, Service Name und ein eigener Datenbankbenutzer müssen von der Schule bzw. dem Datenbankadministrator bereitgestellt werden. Platzhalter in `appsettings.json` funktionieren nicht.
