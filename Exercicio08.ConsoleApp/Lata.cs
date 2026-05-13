using System;

namespace Exercicio08.ConsoleApp;

public class Lata
{
    public double altura;
    public double Diametro;
    public double area;
    public double ObterVolume()
    {
        double area = Math.PI * Math.Pow(Diametro, 2) / 4;
        double volume = altura * area / 1000000;

        return volume;
    }
}