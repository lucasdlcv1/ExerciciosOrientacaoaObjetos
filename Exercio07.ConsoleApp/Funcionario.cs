using System;

namespace Exercicio07.ConsoleApp;

public class Funcionario
{
    public string Nome;
    public double Salario;

    public double TotalVendas;

    public double PorcentagemComissao;

    public double CalculoSalarioTotal(double Salario, double TotalVendas, double PorcentagemComissao)
    {
        double SalarioTotal = Salario + TotalVendas * PorcentagemComissao;

        return SalarioTotal;
    }
}
