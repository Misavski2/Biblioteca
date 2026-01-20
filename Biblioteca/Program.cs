using Biblioteca.Models;
using Biblioteca1.Services;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("--- SISTEMA DE BIBLIOTECA INICIADO ---");

            
            Biblioteca1.Services.Biblioteca sistema = new Biblioteca1.Services.Biblioteca();

            
            Aluno aluno = new Aluno("Misael", "ADS");
            Livro livro1 = new Livro("Clean Code", "Robert Martin");
            Livro livro2 = new Livro("Arquitetura Limpa", "Robert Martin");
            Livro livro3 = new Livro("Teste", "Teste");
            Livro livro4 = new Livro("Teste2", "Teste2");


            sistema.CadastrarPessoa(aluno);
            sistema.CadastrarLivro(livro1);
            sistema.CadastrarLivro(livro2);
            sistema.CadastrarLivro(livro3);
            sistema.CadastrarLivro(livro4);

            Console.WriteLine(); 

            
            Console.WriteLine("Tentativa 1: Pegando Clean Code...");
            sistema.RealizarEmprestimo(aluno, "Clean Code");

            
            Console.WriteLine("\nTentativa 2: Pegando Clean Code de novo...");
            sistema.RealizarEmprestimo(aluno, "Clean Code");

            
            Console.WriteLine("\nTentativa 3: Pegando Arquitetura Limpa...");
            sistema.RealizarEmprestimo(aluno, "Arquitetura Limpa");

            Console.WriteLine("\nTentativa 3: Pegando Teste...");
            sistema.RealizarEmprestimo(aluno, "Teste");

            Console.WriteLine("\nTentativa 3: Pegando Teste2...");
            sistema.RealizarEmprestimo(aluno, "Teste2");


            Console.WriteLine($"\n--- Mochila do {aluno.Nome} ---");
            Console.WriteLine($"Livros na mão: {aluno.livrosEmprestados.Count}");
            foreach (var livro in aluno.livrosEmprestados)
            {
                Console.WriteLine($"- {livro.Titulo}");


            }

            Console.ReadLine();

        }

    }
}