using Exercicio08.ConsoleApp;

Lata NovaLata = new Lata();

NovaLata.Diametro = 80;
NovaLata.altura = 250;

double volume = NovaLata.ObterVolume();

Console.Write($"O volume da lata de oleo eh de {volume:F2} litros.");