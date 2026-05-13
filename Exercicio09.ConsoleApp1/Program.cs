using Exercicio09.ConsoleApp1;

Aluno NovoAluno = new Aluno();

NovoAluno.Nome = "Sísifo";
NovoAluno.Nota1 = 9.8;
NovoAluno.Nota2 = 8.8;
NovoAluno.Nota3 = 2;

double MediaHarmonica = NovoAluno.CalcularMediaHarmonica(NovoAluno.Nota1, NovoAluno.Nota2, NovoAluno.Nota3);

Console.WriteLine($"A media harmonica do aluno {NovoAluno.Nome} foi de {MediaHarmonica:F2}");