int[] categorias = new int[5];
int total = 0;
int mayor = int.MinValue;
int posicionMayor = 0;

for (int i = 0; i < categorias.Length; i++)
{
    Console.Write($"Ingrese libros vendidos en la categoría {i + 1}: ");
    categorias[i] = int.Parse(Console.ReadLine());

    total += categorias[i];

    if (categorias[i] > mayor)
    {
        mayor = categorias[i];
        posicionMayor = i;
    }
}

double promedio = (double)total / categorias.Length;

Console.WriteLine("\nVentas por categoría:");

for (int i = 0; i < categorias.Length; i++)
{
    Console.WriteLine($"Categoría {i + 1}: {categorias[i]} libros");
}

Console.WriteLine($"\nTotal de libros vendidos: {total}");
Console.WriteLine($"Categoría con más ventas: Categoría {posicionMayor + 1}");
Console.WriteLine($"Promedio de ventas: {promedio:F2}");
