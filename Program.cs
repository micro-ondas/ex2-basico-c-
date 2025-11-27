using System;

namespace EventsEx2
{
    class Program
    {
        static void Main(string[] args)
        {
            var p = new Personagem("carlos");
            var r = new Reacoes();

            p.DanoRecebido += r.Reacao1;
            p.DanoRecebido += r.Reacao2;

            p.TomarDano(12);
            p.TomarDano(42);
        }
    }

    public class Personagem
    {
        public string Nome { get; set; }
        public event EventHandler<int> DanoRecebido;

        public Personagem(string nome)
        {
            Nome = nome;
        }

        public void TomarDano(int dano)
        {
            Console.WriteLine($"{Nome} tomou {dano} de dano!");

            DanoRecebido?.Invoke(this, dano);
        }
    }
}