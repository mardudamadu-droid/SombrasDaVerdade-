namespace SombrasDaVerdade;

// Representa uma fase da casa: um ambiente com seu fantasma, seus objetos
// e seus dois enigmas. Responsabilidade: guardar os dados da fase e
// responder perguntas de progresso (quantos puzzles faltam, se concluiu).
public class Ambiente
{
    public string Nome { get; }
    public string NomeDaChave { get; }
    public Fantasma Fantasma { get; }
    public Puzzle[] Puzzles { get; }
    public ObjetoDecorativo[] ObjetosDecorativos { get; }

    public Ambiente(string nome, string nomeDaChave, Fantasma fantasma,
                    Puzzle[] puzzles, ObjetoDecorativo[] objetosDecorativos)
    {
        Nome = nome;
        NomeDaChave = nomeDaChave;
        Fantasma = fantasma;
        Puzzles = puzzles;
        ObjetosDecorativos = objetosDecorativos;
    }

    public int ContarPuzzlesResolvidos()
    {
        int total = 0;
        foreach (Puzzle puzzle in Puzzles)
        {
            if (puzzle.Resolvido)
            {
                total++;
            }
        }
        return total;
    }

    public bool TodosPuzzlesResolvidos()
    {
        return ContarPuzzlesResolvidos() == Puzzles.Length;
    }
}
