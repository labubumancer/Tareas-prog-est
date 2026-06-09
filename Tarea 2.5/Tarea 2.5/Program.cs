Console.WriteLine("Raul Villatoro \n20212020613");

/* Realice un programa que resuelva el calculo en el ejercicio*/

float a, b, c, d, calc;

Console.Write("Ingrese el valor de a: ");
a = float.Parse(Console.ReadLine()!);
Console.Write("Ingrese el valor de b: ");
b = float.Parse(Console.ReadLine()!);
Console.Write("Ingrese el valor de c: ");
c = float.Parse(Console.ReadLine()!);
Console.Write("Ingrese el valor de d: ");
d = float.Parse(Console.ReadLine()!);

calc = (float)((Math.Pow(a, 2) - Math.Pow(b, 3)) / (Math.Pow(c, 1.0/7.0) + 25)) + d;
Console.WriteLine(calc);