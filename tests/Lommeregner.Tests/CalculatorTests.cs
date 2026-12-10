using Lommeregner;
namespace Lommeregner.Tests;
/// <summary>
/// Unit tests for <see cref="Calculator"/>.
/// Navngivning: Metode_Scenarie_ForventetResultat
/// Struktur i hver test: Arrange (forbered), Act (udfør), Assert (kontrollér).
/// </summary>
public class CalculatorTests
{
    // Én instans pr. test: xUnit opretter et nyt CalculatorTests-objekt
    // for hver test, så testene påvirker ikke hinanden.
    private readonly Calculator _calculator = new();
    /// <summary>[Fact] = en test uden parametre.</summary>
    [Fact]
    public void Add_ToPositiveTal_ReturnererSummen()
    {
        // Arrange
        int a = 2, b = 3;
        // Act
        int resultat = _calculator.Add(a, b);
        // Assert
        Assert.Equal(5, resultat);
    }
    [Fact]
    public void Subtract_StortMinusLille_ReturnererDifferensen()
    {
        int resultat = _calculator.Subtract(10, 4);
        Assert.Equal(6, resultat);
    }

    [Theory]
    [InlineData(10, 4, 6)]
    [InlineData(3, 8, -5)]
    [InlineData(-2, -2, 0)]
    public void Subtract_ForskelligeTal_ReturnererKorrektDifferens(int a, int b, int forventet)
    {
        Assert.Equal(forventet, _calculator.Subtract(a, b));
    }
    /// <summary>
    /// [Theory] + [InlineData] = samme test køres flere gange med forskellige data.
    /// Hver InlineData-linje tæller som én test i testrapporten.
    /// </summary>
    [Theory]
    [InlineData(-2, 3, 1)]
    [InlineData(0, 0, 0)]
    [InlineData(-5, -5, -10)]
    public void Add_ForskelligeTal_ReturnererKorrektSum(int a, int b, int forventet)
    {
        Assert.Equal(forventet, _calculator.Add(a, b));
    }

}