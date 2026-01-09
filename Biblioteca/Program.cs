using Biblioteca.Models;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Pessoa> pessoas = new List<Pessoa>();
       

            pessoas.Add(new Aluno("Misael", "ADS"));
            pessoas.Add(new Funcionario("Marina", "Psicologa"));
            pessoas.Add(new Aluno("Ana", "Medicina"));
            pessoas.Add(new Funcionario("Hanna", "Biomedica"));
            pessoas.Add(new Aluno("Larissa", "Estetica"));
            pessoas.Add(new Funcionario("Luca", "Direito"));
            

            foreach ( Pessoa pessoa in pessoas)
            {
                Console.WriteLine($"Nome: {pessoa.Nome}, Tipo: {pessoa.Tipo}, Limite: {pessoa.LimiteDeEmprestimo()}");
            }


            
        }

    }
}