// See https://aka.ms/new-console-template for more information
using Juicer.NewFolder;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("======================================================================");
Console.WriteLine("SIMULACIJA RADA SOKOVNIKA (Kapacitet: 20L)");
Console.WriteLine("======================================================================");
Console.WriteLine();

JuicerFruit juicer = new JuicerFruit(20.0);
int squeezeCounter = 0;
Random random = new Random();

for (int i = 0; i < 100; i++)
{
    squeezeCounter++;

    // Svako 9. ceđenje dodajemo jabuku
    if (squeezeCounter == 9)
    {
        juicer.PerformAction("add");
        squeezeCounter = 0;
    }
    else
    {
        juicer.PerformAction("squeeze");
    }

    Console.WriteLine();
}

// Finalni status
Console.WriteLine("======================================================================");
Console.WriteLine("FINALNI STATUS SOKOVNIKA");
Console.WriteLine("======================================================================");
var (totalJuice, fruitsInContainer, remainingSpace) = juicer.GetStatus();
Console.WriteLine($"Ukupna količina soka: {totalJuice:F2}L");
Console.WriteLine($"Voća u kontejneru: {fruitsInContainer}");
Console.WriteLine($"Preostali prostor: {remainingSpace:F2}L");
Console.WriteLine("======================================================================");
