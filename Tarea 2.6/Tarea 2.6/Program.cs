Console.WriteLine("Raul Villatoro \n20212020613");

/* Ejercicio 6 Tarea 2.*/

float x, y, z, calc;

Console.Write("Ingresa el valor de x: ");
x = float.Parse(Console.ReadLine()!);
Console.Write("Ingresa el valor de y: ");
y = float.Parse(Console.ReadLine()!);
Console.Write("Ingresa el valor de z: ");
z = float.Parse(Console.ReadLine()!);

calc = (float)Math.Sqrt(((5 * x * y) / Math.Pow(z, 3)) + ((x * y) / Math.Pow(z, 2)));
Console.WriteLine(calc);