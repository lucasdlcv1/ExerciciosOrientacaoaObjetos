using System;

namespace Exercicio01.ConsoleApp1;

public class CaixaRetangular()
{
    public decimal comprimento;
    public decimal largura;
    public decimal altura;


    public decimal ObterVolume()
    {
        decimal volume = comprimento * largura * altura;

        return volume;
    }
}