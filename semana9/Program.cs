//Temperaturas de la SemanaUna estación meteorológica necesita registrar las temperaturas máximas de 7 días.El programa debe:Solicitar al usuario las 7 temperaturas.Guardar los datos en un arreglo unidimensional.Mostrar todas las temperaturas registradas.Calcular el promedio semanal.Indicar la temperatura más alta y la más baja.
int[] temperaturas = new int[7];
int suma = 0;
int max = int.MinValue;
int min = int.MaxValue;

for (int i = 0; i < temperaturas.Length; i++)
{
    Console.Write($"Ingrese la temperatura del día {i + 1}: ");
    temperaturas[i] = int.Parse(Console.ReadLine());
    suma += temperaturas[i];

    if (temperaturas[i] > max)
    {
        max = temperaturas[i];
    }

    if (temperaturas[i] < min)
    {
        min = temperaturas[i];
    }
}
Console.WriteLine("\ntemperaturas registradas:");
for (int i = 0; i < temperaturas.Length; i++)
{
    Console.WriteLine($"Día {i + 1}: {temperaturas[i]}°C");
}
double promedio = (double)suma / temperaturas.Length;
Console.WriteLine($"\npromedio semanal: {promedio:F2}°C");
Console.WriteLine($"Temperatura más alta: {max}°C");
Console.WriteLine($"Temperatura más baja: {min}°C");
