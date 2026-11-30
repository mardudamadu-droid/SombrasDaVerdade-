namespace SombrasDaVerdade;

public class Jogo
{
    private EstadoDoJogo estado;

    public void Iniciar()
    {
        estado = new EstadoDoJogo();

        CriarQuarto();

        TransicaoQuartoSalaEstudos();

        CriarSalaEstudos();

        ConfrontoFinal();

        Vitoria();
    }


    private void CriarQuarto()
    {
        var fantasmaQuarto = new Fantasma(
            nome: "Ovis",
            narrativa: "Olá pequeno investigador, te prendi nesse quarto até você me ajudar a resolver esse mistério."
        );

        var puzzleTelefone = new Puzzle(
            nome: "Puzzle telefone",
            instrucao: "Você examina o telefone e tenta ligar para a família da Ovis [Teclado numérico liberado].",
            resposta: "2115",
            dica: "Horário escondido nos objetos da sala."
        );

        var puzzleEstante = new Puzzle(
            nome: "Puzzle estante",
            instrucao: "3 Livros chamam sua atenção:\nAusência Sem Explicação\nDe Portas Fechadas\nLuz no Fim do Corredor",
            resposta: "Sombra",
            dica: "Iniciais dos livros formam uma frase com um significado."
        );

        var objetosDecorativos = new[]
        {
            new ObjetoDecorativo("Papel", "Pedaço de papel escrito: Garota desaparecida."),
            new ObjetoDecorativo("Diário", "Hoje as 21h15 meus pais disseram que vão me levar para jantar."),
            new ObjetoDecorativo("Telefone", "Telefone discável", puzzleTelefone),
            new ObjetoDecorativo("Estante", "Estante de livros", puzzleEstante)
        };

        var quarto = new Ambiente(
            nome: "Quarto",
            nomeDaChave: "Chave do Quarto",
            fantasma: fantasmaQuarto,
            puzzles: new[] { puzzleTelefone, puzzleEstante },
            objetosDecorativos: objetosDecorativos
        );

        var fluxoQuarto = new FluxoAmbiente(
            quarto,
            estado
        );

        fluxoQuarto.IniciarDialogo();

        fluxoQuarto.Interagir();
        
    }

    private void TransicaoQuartoSalaEstudos()
    {
        estado.EstadoAtual = EstadoPartida.Transicao;
        Console.WriteLine($"\n-- Você destranca a porta, e ao abrir você se depara com uma sala de estudos  --\n");
    }

    private void CriarSalaEstudos()
    {
        var fantasmaSala = new Fantasma(
            nome: "Mefis",
            narrativa: "Hmm um investigador, você até que pode me ser útil...\nMe diga investigador, qual horário que eu bati as botas?."
        );

        const string relogioAscii = """
                      . . . 12. . .                  
                  11.               . 1           
                .                       .         
              .                           .       
            .                               .     
          10                                  2   
          .                             M M   .   
        .         H                   M         . 
        .           H H           M M           . 
        .               H       M               . 
        9                 H   M                 3 
        .                                       . 
        .                                       . 
        .                                       . 
          .                                   .   
          8                                   4   
            .                               .     
              .                           .       
                .                       .         
                  7 .       s       . 5           
                      . . . 6 . . .               
    """;

        var puzzleRelogio = new Puzzle(
            nome: "Puzzle relógio",
            instrucao: "Relógio parace estar a muito tempo parado, um ponteiro está quase caindo, e o outro parece estar preso no número.\n" + relogioAscii,
            resposta: "1010",
            dica: "Horário do relógio analógico."
        );

        var objetosDecorativos = new[]
        {
            new ObjetoDecorativo("Relógio", "Relógio de pendulo antigo e quebrado no canto encostado no canto da sala", puzzleRelogio)
        };

        var sala = new Ambiente(
            nome: "Sala de Estudos",
            nomeDaChave: "Chave da Sala de Estudos",
            fantasma: fantasmaSala,
            puzzles: new[] { puzzleRelogio },
            objetosDecorativos: objetosDecorativos
        );

        var fluxoSala = new FluxoAmbiente(
            sala,
            estado
        );

        fluxoSala.IniciarDialogo();

        fluxoSala.Interagir();
        
    }

    private void ConfrontoFinal()
    {
        estado.EstadoAtual = EstadoPartida.ConfrontoFinal;
        Console.WriteLine("");
        Console.WriteLine("""
            Você destranca a porta e, ao abri-la, se depara com um homem de roupas rasgadas e mãos sujas de algo que você só consegue descrever como terra e sangue.
            Seus olhos se encontram na luz baixa, e o próximo movimento dele foi tão difícil de enxergar que as mãos na sua garganta surgiram antes que você pudesse reagir.
            Mesmo assim algo dentro de você percebeu, seu instinto, antes mesmo do que seu cérebro cansado pudesse pensar em qualquer coisa, suas mãos já agarravam os braços dele.
            Lançando contra a mesa os dois caem no chão, mas você prevalece, e o esgana por o que parece uma eternidade, até sair vitorioso.        
        """);
    }
    
    private void Vitoria()
    {
        estado.EstadoAtual = EstadoPartida.Fim;
        Console.WriteLine("\nObrigado por jogar!");
        Console.WriteLine("-----------------");
        Console.WriteLine("-- FIM DA DEMO --");
        Console.WriteLine("-----------------\n");
    }
}
