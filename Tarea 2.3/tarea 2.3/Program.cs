Console.WriteLine("Raul Villatoro \n20212020613");

/*Haga un programa que imprima el volumen de una esfera, deberá capturar el radio de la misma (capturar se refiere a
que el usuario debe digitar dicho valor*/

float rad, vol;
Console.Write("Digite el radio de la esfera: ");
rad = float.Parse(Console.ReadLine());
vol = (float)((4.0 / 3.0) * Math.PI * Math.Pow(rad, 3));
Console.WriteLine($"\nel volumen de la esfera es de: {vol}");