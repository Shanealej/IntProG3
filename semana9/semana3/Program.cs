int[] puntajes = new int[6];
int mayor = int.MinValue;
int mayores500 = 0;

for (int i = 0; i < puntajes.Length; i++)
{
    Console.Write($"Ingrese el puntaje {i + 1}: ");
    puntajes[i] = int.Parse(Console.ReadLine());

    if (puntajes[i] > mayor)
    {
        mayor = puntajes[i];
    }

    if (puntajes[i] > 500)
    {
        mayores500++;
    }
}

// Ordenar de menor a mayor
Array.Sort(puntajes);

Console.WriteLine("\nPuntajes ordenados:");

for (int i = 0; i < puntajes.Length; i++)
{
    Console.WriteLine(puntajes[i]);
}

Console.WriteLine($"\nPuntaje más alto: {mayor}");
Console.WriteLine($"Cantidad de puntajes mayores a 500: {mayores500}");