using Heizungskonfigurator.Context;

Console.WriteLine("Heizungskonfigurator – EF Core Code First");

await using var dbContext = new HeizungskonfiguratorContext();
Console.WriteLine("DbContext wurde mit der Konfiguration aus appsettings.json erstellt.");
Console.WriteLine("Die Datenbank wird über EF-Core-Migrationen erstellt bzw. aktualisiert.");
