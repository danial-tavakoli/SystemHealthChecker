using SystemHealthChecker.Cli.Services;
using Xunit;

namespace SystemHealthChecker.Tests;

public class ConfigLoaderTests
{
    //Fact ist ein Attribut die keine Parameter hat und ein Test ist
    [Fact]

    //Methode die schon erwartet, das es eine Exception werfen wird, wenn die Datei nicht existiert
    public void Load_MissingFile_ThrowsFileNotFoundException()
    {
        // Arrange: Pfad zu einer nicht existierenden Datei bauen
        var missingPath = Path.Combine(
            // Temporärer-Ordner des Systems als Basis für den Pfad
            Path.GetTempPath(),

            "SystemHealthChecker",
            // Ein zufälliger Einweg-Dateiname
            $"{Guid.NewGuid():N}.json");

        // Act & Assert: Beim Laden muss eine Exception fliegen
        Assert.Throws<FileNotFoundException>(() => ConfigLoader.Load(missingPath));
    }

    [Fact]
    public void Load_ValidJson_ReturnsConfig()
{
    // Arrange: Temporäre JSON-Datei mit eindeutigem Namen anlegen
    var tempDir = Path.Combine(Path.GetTempPath(), "SystemHealthCheckerTests");

    // Tempöräres Verzeichnis erstellen
    Directory.CreateDirectory(tempDir);

    // Ordner- und Dateipfad zu einem vollständigen JSON-Pfad zusammensetzen
    var configPath = Path.Combine(tempDir, $"{Guid.NewGuid():N}.json");

    // Minimale Testdaten als JSON-String (Raw String Literal) definieren
    var json = """
        {
        "MinimumFreeDiskPercent": 15,
        "PingTargets": [
            { "Host": "127.0.0.1" }
        ]
        }
        """;
    File.WriteAllText(configPath, json);

    try
    {
        // Act: Config laden
        var config = ConfigLoader.Load(configPath);

        // Assert: Objekt vorhanden und Wert korrekt übernommen
        Assert.NotNull(config);

        //Den wert vom Raw String holen, und zusammenfügen 
        var property = config.GetType().GetProperty("MinFreeDiskPercent");

        //Assert: Objekt vorhanden und konkreten Wert prüfen
        Assert.NotNull(property);

        // Prüft, ob der geladene Schwellwert exakt 15 beträgt
        Assert.Equal(15.0, Assert.IsType<double>(property.GetValue(config)));
    }
    finally
    {
        // Aufräumen, damit keine Testdatei liegen bleibt
        if (File.Exists(configPath))
        {
            File.Delete(configPath);
        }
    }
}

    [Fact]
    // Testet, ob ConfigLoader.Load bei ungültigem JSON eine JsonException wirft
    public void Load_InvalidJson_ThrowsJsonException()
    {
        // Arrange: Temporäre Datei mit ungültigem JSON anlegen
        var tempDir = Path.Combine(Path.GetTempPath(), "SystemHealthCheckerTests");

        //Temporäres Verzeichnis erstellen 
        Directory.CreateDirectory(tempDir);
        var configPath = Path.Combine(tempDir, $"{Guid.NewGuid():N}.json");

        // Absichtlich unvollständiges JSON, um einen Parser-Fehler auszulösen
        File.WriteAllText(configPath, "{ invalid json");

        try
        {
            // Act & Assert: Beim Laden muss ein JSON-Fehler fliegen
            Assert.Throws<System.Text.Json.JsonException>(() => ConfigLoader.Load(configPath));
        }
        finally
        {
            // Temp-Datei wieder entfernen, damit keine Artefakte bleiben
            if (File.Exists(configPath))
            {
                File.Delete(configPath);
            }
        }
    }

    [Fact]
    //Methode die prüft ob ConfigLoader.Load ohne Prüfziel eine InvalidOperationException wirft
    public void Load_WithoutTargets_ThrowsInvalidOperationException()
    {
        // Arrange: Gültiges JSON ohne Prüfziele anlegen
        var tempDir = Path.Combine(Path.GetTempPath(), "SystemHealthCheckerTests");
        Directory.CreateDirectory(tempDir);
        var configPath = Path.Combine(tempDir, $"{Guid.NewGuid():N}.json");

        // Minimale Testdaten als JSON-String (Raw String Literal) definieren. Damit diese zeichen keine Probleme verursachen //
        var json = """
            {
              "MinFreeDiskPercent": 15
            }
            """;
        File.WriteAllText(configPath, json);

        try
        {
            // Act & Assert: Ohne Prüfziel muss die Validierung greifen
            Assert.Throws<InvalidOperationException>(() => ConfigLoader.Load(configPath));
        }
        finally
        {
            if (File.Exists(configPath))
            {
                File.Delete(configPath);
            }
        }
    }

    [Fact]
    // Prüft, ob ConfigLoader.Load bei einer leeren Datei eine JsonException wirft
    public void Load_EmptyFile_ThrowsJsonException()
    {
        // Arrange: Leere temporäre JSON-Datei anlegen
        var tempDir = Path.Combine(Path.GetTempPath(), "SystemHealthCheckerTests");
        Directory.CreateDirectory(tempDir);
        var configPath = Path.Combine(tempDir, $"{Guid.NewGuid():N}.json");

        File.WriteAllText(configPath, string.Empty);

        try
        {
            // Act & Assert: Leeres JSON muss beim Deserialisieren fehlschlagen
            Assert.Throws<System.Text.Json.JsonException>(() => ConfigLoader.Load(configPath));
        }
        finally
        {
            if (File.Exists(configPath))
            {
                File.Delete(configPath);
            }
        }
    }

    // Führt denselben Test mit verschiedenen Eingabewerten (z. B. über [InlineData]) aus
    [Theory]

    // Übergibt als Testfall einen leeren String (entspricht einer leeren Datei)
    [InlineData("")]

    // Prüft, ob leere oder nur aus Leerzeichen bestehende Inhalte eine JsonException werfen
    [InlineData("   \r\n  ")]
    // Prüft, ob leere oder nur aus Leerzeichen bestehende JSON-Dateien eine JsonException werfen
    public void Load_EmptyOrWhitespaceFile_ThrowsJsonException(string content)
    {
        //Pfade Kombinieren
        var tempDir = Path.Combine(Path.GetTempPath(), "SystemHealthCheckerTests");
        Directory.CreateDirectory(tempDir);
        var configPath = Path.Combine(tempDir, $"{Guid.NewGuid():N}.json");

        File.WriteAllText(configPath, content);

        try
        {
            // Erwartet einen Parser-Fehler, weil leeres JSON ungültig ist
            Assert.Throws<System.Text.Json.JsonException>(() => ConfigLoader.Load(configPath));
        }
        finally
        {
            if (File.Exists(configPath))
            {
                File.Delete(configPath);
            }
        }
    }


}
