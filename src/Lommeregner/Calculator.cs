namespace Lommeregner;
/// <summary>
/// En meget simpel lommeregner, der kun understøtter addition og subtraktion.
/// </summary>
/// <remarks>
/// Klassen indeholder KUN regnelogik og ingen Console-kald (input/output).
/// Det gør den let at unit-teste: en test kan kalde metoderne direkte
/// og sammenligne resultatet med den forventede værdi.
/// </remarks>
public class Calculator
{
    /// <summary>Lægger to heltal sammen.</summary>
    /// <param name="a">Første tal.</param>
    /// <param name="b">Andet tal.</param>
    /// <returns>Summen af <paramref name="a"/> og <paramref name="b"/>.</returns>
    public int Add(int a, int b)
    {
        return a + b;
    }
    /// <summary>Trækker det andet tal fra det første.</summary>
    /// <param name="a">Tallet der trækkes fra.</param>
    /// <param name="b">Tallet der trækkes fra <paramref name="a"/>.</param>
    /// <returns>Differensen <paramref name="a"/> - <paramref name="b"/>.</returns>
    public int Subtract(int a, int b)
    {
        return a - b;
    }
}
