/*leer un numero entero y mostrar todos sus antesesores elevados al cubo*/

using Math = System.Math;
int numero;

while (true)
{
    Console.WriteLine("ingrese un numero entero: ");
    if (int.TryParse(Console.ReadLine(), out numero))
    {
        break;
    }
    else
    {
        Console.ForegroundColor=ConsoleColor.Red;
        Console.WriteLine("error . ingrese un numero entero");
        Console.ResetColor();
    }

}
Console.WriteLine("los antecesores del cubo son: ");
int contador = 1;
while(contador < numero)
{
    double cubo = Math.Pow(contador, 3);
    Console.WriteLine($"{contador} elevado al cubo {cubo}");
    contador++;
}