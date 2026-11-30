namespace SombrasDaVerdade;

// Objeto do cenário sem puzzle: ao ser examinado só mostra uma descrição (seção 5.1 da M1).
public class ObjetoDecorativo
{
    public string Nome { get; }
    public string Descricao { get; }
    public Puzzle Puzzle {get;}

    public ObjetoDecorativo(string nome, string descricao, Puzzle puzzle = null)
    {
        Nome = nome;
        Descricao = descricao;
        Puzzle = puzzle;
    }

    public bool PossuiPuzzle()
    {
        return Puzzle != null;
    }

    public void ExibirDescricao()
    {
        Console.WriteLine($"\n-- {Nome} --");
        Console.WriteLine($"{Descricao}");
    }
}
