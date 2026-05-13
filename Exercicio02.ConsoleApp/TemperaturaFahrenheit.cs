using System;

namespace Exercicio02.ConsoleApp;

public class TemperaturaFahrenheit
{
    public decimal graus;

    public decimal ConverterParaCelcius()
    {
        decimal Celsius = (graus - 32) * 5 / 9;

        return Celsius;
    }
}
