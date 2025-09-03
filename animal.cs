using System;                                      // Importa o namespace System (necessário para Console)

namespace DesafioAnimal
{
    // Classe base Animal
    public class Animal
    {
        // Propriedade Nome (só pode ser alterada internamente ou no construtor)
        public string Nome { get; private set; }

        // Construtor recebe o nome do animal
        public Animal(string nome)
        {
            Nome = nome;
        }

        // Método para imprimir apenas o nome
        public virtual void ImprimirDescricao()
        {
            Console.Write($"{Nome}"); // Não quebra a linha ainda
        }
    }

    // Classe derivada Passaro, herdando de Animal
    public class Passaro : Animal
    {
        // Propriedade adicional específica de Passaro
        public double Envergadura { get; private set; }

        // Construtor: recebe nome e envergadura, repassa o nome para a classe base
        public Passaro(string nome, double envergadura) : base(nome)
        {
            Envergadura = envergadura;
        }

        // Sobrescreve o método da classe base para adicionar envergadura
        public override void ImprimirDescricao()
        {
            // Usa o método da base (Animal) para imprimir o nome
            base.ImprimirDescricao();
            // Acrescenta a informação da envergadura
            Console.WriteLine($", Envergadura: {Envergadura} m");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Cria um objeto da classe Passaro com nome "Rex" e envergadura de 1.5
            Passaro p = new Passaro("Rex", 1.5);

            // Exibe a descrição completa
            p.ImprimirDescricao();

            Console.ReadLine(); // Mantém o console aberto
        }
    }
}

