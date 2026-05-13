using Exercicio07.ConsoleApp;

Funcionario NovoFuncionario = new Funcionario();

NovoFuncionario.Nome = "Armando";
NovoFuncionario.Salario = 2000;
NovoFuncionario.TotalVendas = 5000;
NovoFuncionario.PorcentagemComissao = 0.02;

double SalarioTotal = NovoFuncionario.CalculoSalarioTotal(NovoFuncionario.Salario, NovoFuncionario.TotalVendas, NovoFuncionario.PorcentagemComissao);

Console.WriteLine($"O Salario total do {NovoFuncionario.Nome} foi de R$ {SalarioTotal}. ");
