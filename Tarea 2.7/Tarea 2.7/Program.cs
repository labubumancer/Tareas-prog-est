Console.WriteLine("Raul Villatoro /n20212020613");

/* Ejercicio 7 */

float a, b, calc;

Console.Write("ingrese el valor de a: ");
a = float.Parse(Console.ReadLine()!);
Console.Write("ingrese el valor de b: ");
b = float.Parse(Console.ReadLine()!);

calc = (float)Math.Pow((a / b) + (b / a), 2) / (a + b);
Console.WriteLine(calc);