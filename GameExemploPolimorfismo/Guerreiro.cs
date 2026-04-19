public class Guerreiro : Personagem
{
    public Guerreiro(string nome) : base(nome)
    {

    }

    public override void Atacar()
    {
        Console.WriteLine($"{Nome} golpeia com espada! Dano: 50");
    }
}