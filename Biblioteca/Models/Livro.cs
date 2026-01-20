

namespace Biblioteca.Models
{
    public class Livro
    {
        public Guid Id { get; private set; }

        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponivel { get; set; }


        public Livro()
        {
        }

        public Livro(string titulo, string autor)
        {
            Id = Guid.NewGuid();
            Titulo= titulo;
            Autor = autor;
            Disponivel = true;
        }
    }
}
