# Gemeinsames Backend des Heizungskonfigurators und der Verwaltungsapp

Die Lösung `Heizungskonfigurator.slnx` enthält zwei Projekte.

- `Heizungskonfigurator` ist die ASP.NET Core Web-API. Sie registriert die Controller und stellt pro Anfrage einen EF-Core-Kontext bei Bedarf bereit.
- `HeizungskonfiguratorDb` enthält alle Entitäten, den `HeizungskonfiguratorContext`, die Oracle-Konfiguration und die Factory für die EF-Tools.

## Lokal starten

Du brauchst das .NET-10-SDK und ein gültiges HTTPS-Entwicklungszertifikat. Führe die Befehle im Ordner `src/Backend` aus.

```powershell
dotnet dev-certs https --check
dotnet restore Heizungskonfigurator.slnx
dotnet build Heizungskonfigurator.slnx --no-restore
dotnet run --project Heizungskonfigurator --launch-profile https --no-build
```

Falls kein gültiges Zertifikat vorhanden ist, erstellt `dotnet dev-certs https` eines. Mit `dotnet dev-certs https --check --trust` lässt sich prüfen, ob der Rechner ihm vertraut. Mit `dotnet dev-certs https --trust` kann der jeweilige Benutzer das Entwicklungszertifikat lokal als vertrauenswürdig einstufen.

## API prüfen

| Aufruf im Entwicklungsprofil | Erwartetes Ergebnis |
| --- | --- |
| [GET /api/health](https://localhost:5001/api/health) | HTTP 200 mit `{"status":"ok"}`. Prüft nur die Erreichbarkeit der API. |
| [GET /swagger/v1/swagger.json](https://localhost:5001/swagger/v1/swagger.json) | Automatisch erzeugtes OpenAPI-Dokument als JSON. Nur in `Development` verfügbar. |

Das Startprofil `https` leitet HTTP-Anfragen auf Port 5000 mit HTTP 307 auf HTTPS-Port 5001 um. Kann die API keinen HTTPS-Port ermitteln, lehnt sie unverschlüsselte Anfragen mit HTTP 400 ab.

Die API startet ohne Oracle-Zugang. Sie erzeugt beim Start weder Tabellen noch Testdaten. Anmeldung, Rollenprüfung und Lead-Speicherung sind noch nicht implementiert.

## Oracle und EF Core

Setze für den Datenbankzugriff die Umgebungsvariable `ConnectionStrings__HeizungskonfiguratorOracle` mit der freigegebenen Oracle-Verbindungszeichenfolge. Die bisherige Variable `HEIZUNGSKONFIGURATOR_ORACLE` funktioniert weiterhin. Die erste Variable hat Vorrang. Lass den Eintrag in der eingecheckten `appsettings.json` leer und halte Zugangsdaten aus dem Repository heraus.

Der Webserver, die EF-Tools und der parameterlose Konstruktor verwenden dieselbe Oracle-Konfiguration. Der Konstruktor mit `DbContextOptions<HeizungskonfiguratorContext>` übernimmt bereits konfigurierte Optionen unverändert.

### Kontext prüfen

Für `dotnet ef` dient die Datenbankbibliothek sowohl als Ziel- als auch als Startprojekt. Sie enthält das Paket `Microsoft.EntityFrameworkCore.Design` und die Factory.

```powershell
dotnet ef dbcontext info --project HeizungskonfiguratorDb --startup-project HeizungskonfiguratorDb --no-build
```

Der Befehl zeigt Kontext und Provider. Er bestätigt keine erfolgreiche Verbindung zur Datenbank.

### Migrationen

Migrationen gehören in `HeizungskonfiguratorDb`. Die folgenden Befehle sind von der lokalen Startanleitung getrennt. Nur bei einer abgestimmten Ersteinrichtung ohne vorhandene Initialmigration ausführen. `database update` verändert die konfigurierte Datenbank.

```powershell
dotnet ef migrations add InitialCreate --project HeizungskonfiguratorDb --startup-project HeizungskonfiguratorDb
dotnet ef database update --project HeizungskonfiguratorDb --startup-project HeizungskonfiguratorDb
```
