using System;

namespace SistemaFilmes
{
    public class Filme
    {
        public string Titulo { get; private set; }
        public int Duracao { get; private set; }
        public Categoria Genero { get; private set; }

        public Filme(string titulo, int duracao, Categoria genero)
        {
            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException("Titulo nao pode ser vazio.");
            }

            if (duracao <= 0)
            {
                throw new ArgumentException("Duracao invalida.");
            }

            Genero = genero ?? throw new ArgumentNullException("Genero nao pode ser nulo.");

            Titulo = titulo;
            Duracao = duracao;
        }

        public void Exibir()
        {
            Console.WriteLine($"Filme: {Titulo} | Duracao: {Duracao} min | Genero: {Genero.Nome}");
        }
    }
}