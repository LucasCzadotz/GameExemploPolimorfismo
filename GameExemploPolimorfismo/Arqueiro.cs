public class Arqueiro : Personagem
{
    public Arqueiro(string nome) : base(nome)
    {

    }

    public override void Atacar()
    {
        Console.WriteLine($"{Nome} atira flecha! Dano: 35");
    }
}