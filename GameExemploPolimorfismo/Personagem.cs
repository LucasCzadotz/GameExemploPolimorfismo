public abstract class Personagem
{
    public string Nome { get; set; }

    public Personagem(string nome)
    {
        Nome = nome;
    }

    public abstract void Atacar();
}