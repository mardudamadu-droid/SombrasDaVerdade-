namespace SombrasDaVerdade;

// Guarda o estado da partida. É a única fonte da verdade sobre
// em que ponto do jogo o jogador está e o que ele já conquistou.
// Espelha a seção "Dados do Jogo" da M1.
public class EstadoDoJogo
{
    // Constantes de regra definidas na M1 (nome padronizado)
    // public const int PUZZLES_POR_AMBIENTE = 2;
    public const int ERROS_PARA_DICA = 3;
    public const int TOTAL_AMBIENTES = 4;

    public EstadoPartida EstadoAtual { get; set; }
    public int IndiceAmbienteAtual { get; set; }

    // Contador de erros do enigma atual (reseta a cada novo enigma/ambiente)
    public int TentativasErradas { get; set; }

    // Total de dicas aceitas na partida inteira
    public int DicasUsadas { get; set; }

    // Chaves coletadas — array, como definido na M1 (coleção simples permitida)
    public string[] ChavesColecionadas { get; }
    public int TotalChaves { get; private set; }

    public EstadoDoJogo()
    {
        EstadoAtual = EstadoPartida.Narrativa;
        IndiceAmbienteAtual = 0;
        TentativasErradas = 0;
        DicasUsadas = 0;
        ChavesColecionadas = new string[TOTAL_AMBIENTES];
        TotalChaves = 0;
    }

    public void ColetarChave(string nomeDaChave)
    {
        ChavesColecionadas[TotalChaves] = nomeDaChave;
        TotalChaves++;
     
        Console.WriteLine($"\n-- {nomeDaChave} foi coletada --");   
    }

    public void ReiniciarTentativas()
    {
        TentativasErradas = 0;
    }
}
