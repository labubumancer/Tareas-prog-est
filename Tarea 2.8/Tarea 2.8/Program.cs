Console.WriteLine("Raul Villatoro \n20212020613");

/* Ejercicio 8*/

float a, b, c, calc;

Console.Write("Ingrese el valor de a: ");
a = float.Parse(Console.ReadLine()!);
Console.Write("Ingrese el valor de b: ");
b = float.Parse(Console.ReadLine()!);
Console.Write("Ingrese el valor de c: ");
c = float.Parse(Console.ReadLine()!);

calc = (float)(Math.Pow(Math.Pow(Math.Pow(Math.Sqrt(2 * a + 5 * b + c), 1.0 / 3.0), 1.0 / 4.0), 1.0 / 5.0));
Console.WriteLine(calc);