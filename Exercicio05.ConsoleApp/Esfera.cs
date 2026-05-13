using System;

namespace Exercicio05.ConsoleApp;

public class Esfera
{
    public double Raio;

    public static double ObterVolume(double Raio)
    {
        double volume = 4 * Math.PI * Math.Pow(Raio, 3) /3;

        return volume;
    }
}
