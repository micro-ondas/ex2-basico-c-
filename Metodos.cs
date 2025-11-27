
namespace EventsEx2;

public class Reacoes
{
    public void Reacao1(object sender, int dano)
    {
        Console.WriteLine($"Reação 1 -> O personagem sofreu dano moderado: {dano}");
    }

    public void Reacao2(object sender, int dano)
    {
        Console.WriteLine($"Reação 2 -> O personagem está quase morrendo! Dano: {dano}");
    }


}