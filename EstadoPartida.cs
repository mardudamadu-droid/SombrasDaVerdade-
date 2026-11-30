namespace SombrasDaVerdade;

// Estados possíveis da partida, derivados do diagrama de estados da M1.
// (Correção da M1: ConfrontoFinal e Fim agora fazem parte da lista oficial.)
public enum EstadoPartida
{
    Narrativa,
    Puzzle,
    Dica,
    Transicao,
    ConfrontoFinal,
    Fim
}

