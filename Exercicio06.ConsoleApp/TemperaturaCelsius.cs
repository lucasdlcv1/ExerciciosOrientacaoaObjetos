using System;

//(0 °C × 9/5) + 32 = 32 °F

namespace Exercicio06.ConsoleApp;

public class TemperaturaCelsius
{

    public decimal graus;

    public decimal ConverterParaFahrenheit()
    {
        decimal Celsius = (graus * 9 / 5) + 32;

        return Celsius;
    }
}

