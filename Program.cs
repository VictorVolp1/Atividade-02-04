using SistemaFilmes;

namespace SistemaFilmes
{
    class Program
    {
        static void Main(string[] args)
        {
            Categoria acao = new Categoria("Acao");
            Categoria drama = new Categoria("Drama");

            Filme filme1 = new Filme("Velozes e Furiosos", 130, acao);
            Filme filme2 = new Filme("Homem Aranha 2", 127, acao);
            Filme filme3 = new Filme("A Espera de um Milagre", 189, drama);
            Filme filme4 = new Filme("O Agente Secreto", 160, drama);
            Filme filme5 = new Filme("Planeta dos Macacos: A Guerra", 140, acao);

            filme1.Exibir();
            filme2.Exibir();
            filme3.Exibir();
            filme4.Exibir();
            filme5.Exibir();
        }
    }
}