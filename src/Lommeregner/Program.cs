// ------------------------------------------------------------------
// Program.cs - indgangspunkt for konsolapplikationen "Lommeregner".
//
// Programmet læser tre kommandolinje-argumenter:
// <tal1> <operator> <tal2>
// Eksempler:
// dotnet run --project src/Lommeregner -- 5 + 3 -> 8
// docker run --rm lommeregner 10 - 4 -> 6
//
// Exit-koder: 0 = succes, 1 = forkert input.
// Exit-koden bruges bl.a. af pipelinen, som kan se om programmet fejlede.
// ------------------------------------------------------------------
using Lommeregner;
// 1) Kontrollér at der er præcis tre argumenter.
if (args.Length != 3)
{
    Console.WriteLine("Brug: Lommeregner <tal1> <+|-> <tal2>");
    Console.WriteLine("Eksempler: Lommeregner 5 + 3 eller: Lommeregner 10 - 4");
    return 1;
}
// 2) Konvertér tekst til heltal. TryParse returnerer false ved ugyldigt input
// i stedet for at kaste en exception.
if (!int.TryParse(args[0], out int a) || !int.TryParse(args[2], out int b))
{
    Console.WriteLine("Fejl: begge tal skal være heltal.");
    return 1;
}
// 3) Udfør beregningen. Selve regnelogikken ligger i Calculator-klassen,
// så den kan testes uafhængigt af konsollen.
var calculator = new Calculator();
switch (args[1])
{
    case "+":
        Console.WriteLine(calculator.Add(a, b));
        return 0;
    case "-":
        Console.WriteLine(calculator.Subtract(a, b));
        return 0;
    default:
        Console.WriteLine($"Fejl: ukendt operator '{args[1]}'. Brug + eller -.");
        return 1;
}