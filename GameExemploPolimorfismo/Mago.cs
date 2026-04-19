public class Mago : Personagem
{
    public Mago(string nome) : base(nome)
    {

    }

    public override void Atacar()
    {
        Console.WriteLine($"{Nome} lança magia! Dano: 80");
    }
}