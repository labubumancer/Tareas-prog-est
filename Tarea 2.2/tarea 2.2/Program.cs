Console.WriteLine("Raul Villatoro \n20212020613");
/* Pregunte al usuario el radio y la altura de un cono, luego el programa deberá imprimir el volumen del cono */

Console.Write("Ingrese el radio del cono: ");
float radio = float.Parse(Console.ReadLine());
Console.Write("Ingrese la altura del cono: ");
float altura = float.Parse(Console.ReadLine());

float volumenCono = (float)(Math.PI * Math.Pow(radio, 2) * altura) / 3;
Console.WriteLine($"\nEl volumen del cono es {volumenCono}");