Console.WriteLine("Raul Villatoro \n20212020613");

/* Pregunte al usuario la base y la altura de un triángulo, luego el programa deberá mostrar el área de dicho triangulo. */

Console.Write("Digite la base del triangulo: ");
float baseTriang = float.Parse(Console.ReadLine());
Console.Write("Digite la altura del triangulo: ");
float altTriang = float.Parse(Console.ReadLine());

float area = (baseTriang * altTriang) / 2;
Console.WriteLine($"El area del triangulo es de {area}");