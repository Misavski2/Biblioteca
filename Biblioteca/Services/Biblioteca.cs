using Biblioteca.Models;

namespace Biblioteca1.Services
{
    public class Biblioteca
    {
        private List<Livro> Livros { get; set; }
        public List<Pessoa> Pessoas { get; set; }

        public Biblioteca()
        {
            Livros = new List<Livro>();
            Pessoas = new List<Pessoa>();
        }

        public void CadastrarPessoa(Pessoa novaPessoa)
        {
            Pessoas.Add(novaPessoa);
            Console.WriteLine($"{novaPessoa.Nome} foi cadastrado(a) com sucesso!");
        }


        public void CadastrarLivro(Livro novoLivro)
        {
            Livros.Add(novoLivro);
            Console.WriteLine($"O livro {novoLivro.Titulo} foi cadastrado com sucesso!");
        }

        public Livro BuscarLivroPorTitulo(string termoBusca)
        {
            foreach(Livro livro in Livros)
            {
                if (livro.Titulo.ToUpper().Contains(termoBusca.ToUpper()))
                {
                    return livro;
                }
            }

            return null;
        }

        public void RealizarEmprestimo(Pessoa pessoa, string nomeDoLivro)
        {
            Livro livroEncontrado = BuscarLivroPorTitulo(nomeDoLivro);

            if(livroEncontrado == null)
            {
                Console.WriteLine("Livro não encontrado!");
                return;
            }

            if(livroEncontrado.Disponivel == false)
            {
                Console.WriteLine("O livro não está disponível no momento.");
                return;
            }


            int quantidadeAtual = pessoa.livrosEmprestados.Count;
            int limitePermitido = pessoa.LimiteDeEmprestimo();


            if(quantidadeAtual >= limitePermitido)
            {
                Console.WriteLine($"Erro: Voce já atingiu o seu limite de {limitePermitido} empréstimos.");
                return;

            }

            //Se  passou por todos os returns: 
            livroEncontrado.Disponivel = false;
            
            pessoa.livrosEmprestados.Add(livroEncontrado);

            Console.WriteLine($"O livro {livroEncontrado.Titulo} agora está com {pessoa.Nome}");


        }
    }
}
