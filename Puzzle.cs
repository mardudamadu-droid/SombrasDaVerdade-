namespace SombrasDaVerdade;

// Representa um enigma interativo do cenário.
// Responsabilidade: guardar enunciado, resposta, dica e o status "resolvido",
// além de comparar a resposta do jogador com a resposta correta.
public class Puzzle
{
    public string Nome { get; }
    public string Instrucao { get; }
    public string Resposta { get; }
    public string Dica { get; }
    public bool Resolvido { get; private set; }

    public Puzzle(string nome, string instrucao, string resposta, string dica)
    {
        Nome = nome;
        Instrucao = instrucao;
        Resposta = resposta;
        Dica = dica;
        Resolvido = false;
    }

    // Compara a resposta ignorando maiúsculas/minúsculas, espaços e
    // separadores (aceita "21:15", "21h15" ou "21 15", por exemplo).
    public bool RespostaCorreta(string respostaJogador)
    {
        return Normalizar(Resposta) == Normalizar(respostaJogador);
    }

    public void MarcarComoResolvido()
    {
        Resolvido = true;
    }

    private static string Normalizar(string texto)
    {
        return texto.Trim().ToUpperInvariant()
                    .Replace(":", "")
                    .Replace("H", "")
                    .Replace(" ", "");
    }

    public void ResolverPuzzle(EstadoDoJogo estado)
    {
        estado.EstadoAtual = EstadoPartida.Puzzle;

        Console.WriteLine(Instrucao +'\n');

        while (!Resolvido)
        {
            Console.Write("Digite sua resposta:");
            string entrada = Console.ReadLine() ?? string.Empty;

            if (RespostaCorreta(entrada))
            {
                MarcarComoResolvido();
                estado.ReiniciarTentativas();
                Console.WriteLine("Resposta correta.");
                return;
            }

            estado.TentativasErradas++;
            Console.WriteLine("Resposta incorreta.");

            if (estado.TentativasErradas >= EstadoDoJogo.ERROS_PARA_DICA)
            {
                estado.EstadoAtual = EstadoPartida.Dica;
                Console.WriteLine($"Dica: {Dica}");
            }
        }
    }
}
