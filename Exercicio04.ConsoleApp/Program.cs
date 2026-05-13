//4) Crie um programa para calcular o consumo de combustível por Km. Deverá ser 
//informado a kilometragem Inicial e Final do Percurso do Veículo. Deverá ser
//informado o Consumo de Combustível

using Exercicio04.ConsoleApp;

Veiculo carro = new Veiculo();

carro.kminicial = 1000;
carro.kmfinal = 2000;
carro.tanque = 30;

decimal consumo = ConsumoMedio.ObterConsumoMedio(carro.kminicial, carro.kmfinal, carro.tanque);

Console.WriteLine($"O consumo foi de {consumo:F2} km/l.");