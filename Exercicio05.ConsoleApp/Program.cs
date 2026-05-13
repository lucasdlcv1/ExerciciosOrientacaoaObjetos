using Exercicio05.ConsoleApp;


Esfera sphere = new Esfera();

sphere.Raio = 2;

double Volume = Esfera.ObterVolume(sphere.Raio);

Console.WriteLine($"O volume da esfera eh de {Volume:F2} cm³.");