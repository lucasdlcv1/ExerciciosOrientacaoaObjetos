using Exercicio10.ConsoleApp;

Aluno NovoAluno = new Aluno();

NovoAluno.Nome = "Alfredo";
NovoAluno.Nota1 = 9.9;
NovoAluno.Nota2 = 8.3;
NovoAluno.PesoNota1 = 1;
NovoAluno.PesoNota2 = 2;

double MediaPonderada = NovoAluno.ObterMediaPonderada(NovoAluno.Nota1, NovoAluno.Nota2, NovoAluno.PesoNota1, NovoAluno.PesoNota2);

Console.WriteLine($"A media ponderada do aluno {NovoAluno.Nome} foi de {MediaPonderada:F2}");