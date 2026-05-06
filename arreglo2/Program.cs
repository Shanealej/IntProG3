//creavun arreglo de notas de 15 estudiantes , luego calcula el promedio de las notas y 3 primeros lugares. no se pueden ingresar notas menores a 0 ni mayores a 100
int [] notas =  new int[15];
int suma = 0, counterror = 0; 
double promedio = 0;
for (int i = 0; i < notas.Length; i++)
{
    if(counterror >= 3)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("intentalo denuevpo mas tarde");
        Console.ResetColor();
    }
    try
    {
        Console.WriteLine("Ingrese la nota del estudiante numero " + (i + 1) + ":");
        int nota = int.Parse(Console.ReadLine());
        if(nota < 0 || nota > 100)
        {
            throw new ArgumentOutOfRangeException("nota", "La nota debe estar entre 0 y 100.");
        }
        notas[i] = nota;
    }
    catch (FormatException)
    {
        Console.ForegroundColor = ConsoleColor.Red; 
        Console.WriteLine("por favor ingrese un numero valido");
        i--;//para volver a pedir la misma peticion
        Console.ResetColor();
        counterror++;
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.ForegroundColor = ConsoleColor.Red; 
        Console.WriteLine(ex.Message);
        i--;//para volver a pedir la misma peticion
        Console.ResetColor();
    }
}
foreach(int nota in notas)
suma += nota;
promedio = (double)suma / notas.Length;
Console.WriteLine($"promedio: {promedio:F2}");

Array.Sort(notas);
Array.Reverse(notas);
for (int i = 0; i < 3; i++)
{
    Console.WriteLine($"lugar {i + 1}: {notas[i]}");
}