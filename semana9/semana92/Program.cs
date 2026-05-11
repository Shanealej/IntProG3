int[] ventas = new int[7];
int total = 0;
int menor = int.MaxValue;
int diasMayores150 = 0;

for (int i = 0; i < ventas.Length; i++)
{
    Console.Write($"Ingrese las ventas del día {i + 1}: ");
    ventas[i] = int.Parse(Console.ReadLine());

    total += ventas[i];

    if (ventas[i] > 150)
    {
        diasMayores150++;
    }

    if (ventas[i] < menor)
    {
        menor = ventas[i];
    }
}

Console.WriteLine("\nVentas registradas:");

for (int i = 0; i < ventas.Length; i++)
{
    Console.WriteLine($"Día {i + 1}: {ventas[i]}");
}

Console.WriteLine($"\nTotal vendido: {total}");
Console.WriteLine($"Días con ventas mayores a 150: {diasMayores150}");
Console.WriteLine($"Venta más baja: {menor}");