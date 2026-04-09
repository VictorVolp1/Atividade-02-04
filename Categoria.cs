using System;

namespace SistemaFilmes
{
    public class Categoria
    {
        public string Nome { get; }

        public Categoria(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
            {
                throw new ArgumentException("Nome da categoria nao pode ser vazio.");
            }

            Nome = nome;
        }
    }
}