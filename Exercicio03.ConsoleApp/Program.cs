// 3) Crie um programa para calcular o volume de um Cilindro

using Exercicio03.ConsoleApp;

VolumeCilindro Cilindro = new VolumeCilindro();

Cilindro.Diametro = 30;
Cilindro.altura = 100;

double volume = Cilindro.ObterVolume();

Console.WriteLine($"O Volume do cilindro é: {volume:F2} cm³");