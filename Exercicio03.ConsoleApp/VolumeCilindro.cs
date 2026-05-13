using System;

namespace Exercicio03.ConsoleApp;

public class VolumeCilindro()
{
    public double altura;
    public double Diametro;
    public double area;
    public double ObterVolume()
    {
        double area = Math.PI * Math.Pow(Diametro, 2) / 4;
        double volume = altura * area;

        return volume;
    }
}
