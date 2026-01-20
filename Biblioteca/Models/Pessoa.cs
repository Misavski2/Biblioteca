namespace Biblioteca.Models
{
    public abstract class Pessoa
    {
        public Guid Id { get; private set; }
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; }
        public List<Livro> livrosEmprestados { get; set; } = new List<Livro>();


        //Construtor padrão.
        public Pessoa() 
        {
        }

        //Construtor com parametros.
        public Pessoa(string nome, string tipo)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Tipo = tipo;
          
        }



        public abstract int LimiteDeEmprestimo(); //Metodo abstrato que altera de acordo com o tipo de pessoa.
        

        
    }
}
