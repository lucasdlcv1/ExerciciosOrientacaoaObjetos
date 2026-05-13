using System;

namespace Exercicio04.ConsoleApp;

public class ConsumoMedio
{
    public static decimal ObterConsumoMedio(decimal kminicial, decimal kmfinal, decimal tanque)
    {
        decimal consumo = (kmfinal - kminicial) / tanque;

        return consumo;
    }
}
