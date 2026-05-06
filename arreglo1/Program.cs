/*almacenar 10 edades en un arrelo , luego calcular el promedio de edades, el maxixmo y el minimo*/
//crear arreglo

int[] edades = new int[10];


//pedir edades
for(int i = 0; i < edades.Length; i++ )
{
    try
    {
    Console.WriteLine("Ingrese la edad numero " + (i + 1) + ":");
    edades[i] = int.Parse(Console.ReadLine());
    }
     catch (FormatException)
{
    
        Console.ForegroundColor = ConsoleColor.Red; 
        Console.WriteLine("por favor ingrese un numero valido");
        i--;//para volver a pedir la misma peticion
        Console.ResetColor();
}

}

//calcular maximo y minimo
int suma = 0, maximo = edades[0],minimo = edades[0];
foreach(int edad in edades)
{
    suma += edad;
    if(edad > maximo)
    {
        maximo = edad;
    }
    if(edad < minimo)
    {
        minimo = edad;
    }
}
double promedio = (double)suma / edades.Length;
//mostrar resultados
Console.WriteLine("El promedio de edades es: " + promedio);
Console.WriteLine("La edad maxima es: " + maximo);
Console.WriteLine("La edad minima es: " + minimo);