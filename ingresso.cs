using System;

namespace DesafioIngressoCinema
{
    // Classe que representa o ingresso
    public class Ingresso
    {
        // Propriedades
        public string Filme { get; private set; }
        public double Preco { get; private set; }
        public int QuantidadeDisponivel { get; private set; }

        // Construtor
        public Ingresso(string filme, double preco, int quantidadeInicial)
        {
            Filme = filme;
            Preco = preco;
            QuantidadeDisponivel = quantidadeInicial;
        }

        // Método para comprar ingressos
        public bool Comprar(int quantidade)
        {
            if (quantidade <= QuantidadeDisponivel && quantidade > 0)
            {
                QuantidadeDisponivel -= quantidade;
                return true;
            }
            else
            {
                Console.WriteLine("Não há ingressos suficientes disponíveis!");
                return false;
            }
        }

        // Método para exibir os dados do ingresso
        public void ExibirDados()
        {
            Console.WriteLine($"Filme: {Filme}, Preço: R${Preco}, Disponíveis: {QuantidadeDisponivel}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Criando ingresso de cinema
            Ingresso ingresso = new Ingresso("Aventura Épica", 30.00, 10);

            // Exibe os dados iniciais
            ingresso.ExibirDados();

            // Compra de 2 ingressos
            ingresso.Comprar(2);

            // Exibe os dados após a compra
            ingresso.ExibirDados();

            Console.ReadLine();
        }
    }
}
