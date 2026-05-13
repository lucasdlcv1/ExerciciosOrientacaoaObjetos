//2) Crie um programa para converter a temperatura de graus Fahrenheit para graus Celsius

using Exercicio02.ConsoleApp;

TemperaturaFahrenheit fahrenheit = new TemperaturaFahrenheit();

fahrenheit.graus = 100;

decimal temperaturaCelsius = fahrenheit.ConverterParaCelcius();

Console.WriteLine($"A conversao de {fahrenheit.graus:F1} °F resultou em: {temperaturaCelsius:F1} °C");