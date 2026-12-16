# Setup

## Voraussetzungen

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (Windows/Mac) oder docker-ce + compose-Plugin (Linux)
- EF-Core-Tool: `dotnet tool install --global dotnet-ef`
  - `~/.dotnet/tools` muss im PATH sein

## Einmaliges Setup

```bash
docker compose up -d --wait
dotnet restore
dotnet ef database update --project src/CodeFirstDb --startup-project src/Backend
```

### Testdaten laden (optional)

```bash
docker exec -i heizungskonfigurator-oracle sqlplus -S heizung/heizung@//localhost:1521/FREEPDB1 < src/CodeFirstDb/SeedData.sql
```

Füllt alle Tabellen mit fiktiven Testdaten (Benutzer, Bausteine, Katalogversion, Fragen, Regeln, Leads). Das Skript kann nur einmal ausgeführt werden — bei doppelter Ausführung schlagen die Inserts wegen Duplikaten fehl. Nach einem Reset der Datenbank (`docker compose down -v`) kann es erneut ausgeführt werden.

## Täglicher Start

```bash
docker compose up -d --wait
dotnet run --project src/Backend
```

Die API läuft auf http://localhost:5000.

## Stoppen

```bash
# API mit Ctrl+C beenden, dann:
docker compose down
```

Die Daten bleiben im Docker-Volume erhalten.

## Nach einem Pull mit neuen Migrationen

```bash
docker compose up -d --wait
dotnet ef database update --project src/CodeFirstDb --startup-project src/Backend
```

## Datenbank komplett zurücksetzen

```bash
docker compose down -v
docker compose up -d --wait
dotnet ef database update --project src/CodeFirstDb --startup-project src/Backend
```

## Neue Migration erstellen

```bash
dotnet ef migrations add <Name> --project src/CodeFirstDb --startup-project src/Backend
```

## ConnectionString überschreiben

Der Standard-ConnectionString in `src/Backend/appsettings.json` zeigt auf den Docker-Container. Wer eine eigene Oracle-Instanz nutzt, kann ihn per Umgebungsvariable überschreiben:

```bash
export ConnectionStrings__HeizungskonfiguratorOracle="User Id=BENUTZER;Password=PASSWORT;Data Source=localhost:1521/SERVICE_NAME"
```
