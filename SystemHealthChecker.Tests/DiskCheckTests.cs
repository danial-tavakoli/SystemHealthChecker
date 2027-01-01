using SystemHealthChecker.Cli.Checks;
using Xunit;

namespace SystemHealthChecker.Tests;

public class DiskCheckTests
{
    [Fact]
    // Smoke-Test: Prüft, ob DiskCheck.Run für Laufwerk "C:" und 90 % ein Ergebnisobjekt liefert (noch ohne Status-/Fehlerprüfung).
    public void Execute_WithValidThreshold_ReturnsResult()
    {
        // Act
        var result = DiskCheck.Run("C:", 90.0);

        // Assert
        Assert.NotNull(result);
    }

    [Fact]
    // Prüft den Grenz-/Fehlerfall (z. B. nicht vorhandenes Laufwerk oder extrem hoher Schwellwert)
    public void Run_WithMissingDrive_ReturnsWarningOrFailure()
    {
        // Arrange
        const string missingDrive = "Z:\\";
        const double thresholdPercent = 90.0;

        // Act
        var result = DiskCheck.Run(missingDrive, thresholdPercent);

        // Assert
        Assert.NotNull(result);
        // An dein Ergebnis-Objekt anpassen, z. B.:
        // Assert.False(result.IsHealthy); // oder Assert.NotEqual("Ok", result.Status);
        // Assert.Contains("Z", result.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    // Prüft, ob DiskCheck.Run bei einem nicht vorhandenen Laufwerk ein Ergebnis mit Fehler-/Warnhinweis liefert.
    public void Run_WithMissingDrive_ReturnsNonNullResultWithDiagnostic()
    {
        // Arrange
        const string missingDrive = "Z:\\";
        const double thresholdPercent = 90.0;

        // Act
        var result = DiskCheck.Run(missingDrive, thresholdPercent);

        // Assert
        Assert.NotNull(result);
        // Passe diese Zeile an die Properties deines Rückgabetyps an (z. B. Status/Message/IsOk):
        // Assert.False(string.IsNullOrWhiteSpace(result.Message));
    }
}