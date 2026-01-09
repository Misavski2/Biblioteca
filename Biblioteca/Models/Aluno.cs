namespace Biblioteca.Models
{
    public class Aluno : Pessoa
    {
        public Guid Matricula { get; private set; }
        public string Curso { get; set; }

        public Aluno(string nome, string curso) : base(nome, "Aluno")
        {
            Matricula = Guid.NewGuid();
            Curso = curso;
        }

        public override int LimiteDeEmprestimo()
        {
            return 3;
        }
        
    }
}
