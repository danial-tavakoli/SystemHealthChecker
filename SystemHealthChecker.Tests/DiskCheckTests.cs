using SystemHealthChecker.Cli.Checks;
using Xunit;

namespace SystemHealthChecker.Tests;

public class DiskCheckTests
{
    [Fact]
    // Prüft, ob DiskCheck bei einem realistischen Schwellwert ein Ergebnis liefert
    public void Execute_WithValidThreshold_ReturnsResult()
    {
        // Arrange
        // simple werte sind ausreichend
        // Act
        var result = DiskCheck.Run("C:", 90.0);

        // Ausführen der tests.
        Assert.NotNull(result);
    }
}