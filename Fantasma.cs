namespace SombrasDaVerdade;

// Representa o NPC fantasma que narra a história de cada ambiente.
// Responsabilidade: guardar identidade e narrativa de abertura da fase.
public class Fantasma
{
    public string Nome { get; }
    public string Narrativa { get; }

    public Fantasma(string nome, string narrativa)
    {
        Nome = nome;
        Narrativa = narrativa;
    }
}

