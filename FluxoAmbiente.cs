namespace SombrasDaVerdade;

public class FluxoAmbiente
{
    public Ambiente Ambiente;
    public EstadoDoJogo Estado;

    public FluxoAmbiente(Ambiente ambiente, EstadoDoJogo estado)
    {
        Ambiente = ambiente;
        Estado = estado;
    }
    
    public void IniciarDialogo()
    {
        Estado.EstadoAtual = EstadoPartida.Narrativa;
        Fantasma fantasma = Ambiente.Fantasma;

        Console.WriteLine($"\n=== {Ambiente.Nome} ===\n");
        Console.WriteLine($"{fantasma.Nome}: \"{fantasma.Narrativa}\"");
    }

    public void Interagir()
    {
        // Enquanto não resolveu todos os puzzles, continue no ambiente
        while (!Ambiente.TodosPuzzlesResolvidos())
        {
            // Examina o ambiente ate escolher um puzzle
            var puzzle = ExaminarObjetos();
            // Quanto escolhe um puzzle, comeca ele
            if (puzzle != null)
            {
                puzzle.ResolverPuzzle(Estado);
            }
        }

        Console.WriteLine($"\nTodos os desafios de {Ambiente.Nome} foram completados.");
        Estado.ColetarChave(Ambiente.NomeDaChave);
    }

    public Puzzle ExaminarObjetos()
    {
        // Pega os objetos do ambiente
        ObjetoDecorativo[] objetosDecorativos = Array.FindAll(Ambiente.ObjetosDecorativos, obj => !obj.PossuiPuzzle() || !obj.Puzzle.Resolvido);

        while (true)
        {
            // Mostra os objetos interagiveis
            Console.WriteLine($"\nObjetos que chamam sua atenção no {Ambiente.Nome}:");
            for (int i = 0; i < objetosDecorativos.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {objetosDecorativos[i].Nome}");
            }
            // Jogador seleciona um objeto
            Console.Write("Escolha um objeto para interagir: ");
            string entrada = Console.ReadLine();
            // Se nao estiver na lista, invalido (rode o loop de novo)
            if (!int.TryParse(entrada?.Trim(), out int escolha) ||
                escolha < 1 ||
                escolha > objetosDecorativos.Length)
            {
                Console.WriteLine("Opção inválida.");
                continue;
            }
            // se for objeto valido, pegue ele
            ObjetoDecorativo objeto = objetosDecorativos[escolha - 1];
            objeto.ExibirDescricao();
            // se nao for um puzzle pergunte, pule pro loop de novo
            if (!objeto.PossuiPuzzle())
            {
                continue;
            }
            // se for um puzzle
            Console.WriteLine($"Você encontrou um enigma: \"{objeto.Puzzle.Nome}\".");
            Console.WriteLine("(Se iniciado só é possível sair após a conclusão do puzzle.)");
            Console.Write("Deseja começar o puzzle agora? (s/n): ");
            string confirmar = Console.ReadLine()?.Trim().ToLowerInvariant();
            Console.WriteLine("");
            // se o jogador confirmar, pare o loop e retorne o puzzle
            if (confirmar is "s" or "sim")
            {
                return objeto.Puzzle;
            }
            // se negar, rode de novo
            Console.WriteLine("Você decide não iniciar o puzzle agora e observa o ambiente novamente.");
        }
    }

    

}