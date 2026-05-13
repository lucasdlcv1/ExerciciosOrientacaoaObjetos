using System;

namespace Exercicio10.ConsoleApp;

public class Aluno
{
    public string Nome;
    public double Nota1;
    public double Nota2;

    public double PesoNota1;

    public double PesoNota2;

    public double ObterMediaPonderada(double Nota1, double Nota2, double PesoNota1, double PesoNota2)
    {
        double MediaPonderada = ((Nota1 * PesoNota1) + (Nota2 * PesoNota2)) / (PesoNota1 + PesoNota2);

        return MediaPonderada;
    }

}

