using System;

namespace Exercicio09.ConsoleApp1;

public class Aluno
{
    public string Nome;
    public double Nota1;
    public double Nota2;
    public double Nota3;


    public double CalcularMediaHarmonica(double Nota1, double Nota2, double Nota3)
    {
        double MediaHarmonica = 3 / ((1 / Nota1) + (1 / Nota2) + (1 / Nota3));

        return MediaHarmonica;
    }
}
