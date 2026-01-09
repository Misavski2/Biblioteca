namespace Biblioteca.Models
{
    public class Funcionario : Pessoa
    {
       public string Cargo { get; set; }

        public Funcionario(string nome, string cargo) : base(nome, "Funcionario")
        {
            
            Cargo = cargo;
        }

        public override int LimiteDeEmprestimo()
        {
            return 5;
        }

    }
}
