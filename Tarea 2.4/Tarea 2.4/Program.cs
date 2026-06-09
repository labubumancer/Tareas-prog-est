Console.WriteLine("Raul Villatoro \n20212020613");

/* Haga un programa que imprima la superficie total de un cilindro, debe capturar el radio y la altura para poder realizar
dicho cálculo. */

float rad, alt, sup;
Console.Write("Ingrese el radio del cilindro: ");
rad = float.Parse(Console.ReadLine());
Console.Write("Ingrese la altura del cilindro: ");
alt = float.Parse(Console.ReadLine());

sup = (float)((2 * Math.PI * Math.Pow(rad, 2)) + (2 * Math.PI * rad * alt));
Console.WriteLine($"La superficie total del cilindro es de {sup}");