using Exercicio06.ConsoleApp;

TemperaturaCelsius celsius = new TemperaturaCelsius();

celsius.graus = 100;

decimal TemperaturaFahrenheit = celsius.ConverterParaFahrenheit();

Console.WriteLine($"A conversao de {celsius.graus:F1} °F resultou em: {TemperaturaFahrenheit:F1} °C");