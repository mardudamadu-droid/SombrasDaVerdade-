# SombrasDaVerdade-
Jogo narrativo de investigação e escape room. O jogador controla um investigador aposentado preso na própria casa por uma força sobrenatural, depois de trazer evidências de um caso de assassinato
**1. Apresentação do jogo

1.1 Integrantes**
Izadora Maria Vitoretti Augusto
Maria Eduarda Nabarro Lima
Jogo-base Sombras da Verdade (Projeto 2, 2025.2), criado por Gianluca Zanetti, Paulo Almeida, Maria Eduarda Nabarro Lima, Vitor Censi e Vitor Luna. Esta versão é uma adaptação em C# (console) feita para a disciplina de Lógica e Programação.

**1.2 Conceito e sinopse**
Jogo narrativo de investigação e escape room. O jogador controla um investigador aposentado preso na própria casa por uma força sobrenatural, depois de trazer evidências de um caso de assassinato. Um fantasma avisa que, para escapar de um "fim cruel", ele precisa descobrir o que aconteceu com os jovens mortos na casa, vítimas do próprio pai, um médico obcecado por modificações corporais.
Em cada ambiente um fantasma conta parte da história e deixa pistas para os puzzles que revelam a chave da próxima porta. O jogo termina em um confronto final com o assassino.

**1.3 Objetivo do jogador**
Examinar os objetos de cada ambiente, resolver todos os puzzles para obter a chave, abrir a porta seguinte e chegar ao confronto final.

**1.4 Comandos básicos**
Regras principais: erros de resposta são contados; após 3 erros o fantasma oferece uma dica; ao resolver todos os puzzles do ambiente (2 no Quarto e 1 na Sala de Estudos) a chave é coletada automaticamente e a porta se abre. Não há derrota: o jogo termina quando a narrativa acaba.

**1.5 Como compilar e executar** 
Requisitos
SDK: .NET SDK 8.0 (net8.0). Para conferir a versão instalada, rode dotnet --version (deve começar com 8.).
Dependências externas: nenhuma. O jogo usa só a biblioteca padrão do .NET.
Sistema: Windows, macOS ou Linux, com um terminal que aceite UTF-8. O programa já define Console.OutputEncoding = UTF8, mas se os acentos saírem errados, troque o terminal por um que use UTF-8.
Arquivo de projeto (SombrasDaVerdade.csproj) 

<Project Sdk="[Microsoft.NET](http://microsoft.net/).Sdk">
   <PropertyGroup>
    <OutputType>Exe</OutputType>
     <TargetFramework>net8.0</TargetFramework>
       <ImplicitUsings>enable</ImplicitUsings>
         <Nullable>disable</Nullable>
        <Nullable>disable</Nullable>
     <RootNamespace>SombrasDaVerdade</RootNamespace>
     </PropertyGroup>
  </Project>

**Passo a passo a partir de uma cópia limpa**
Baixe o ZIP do código pelo link do Drive (seção 1.1) e extraia em uma pasta vazia.
Abra o terminal dentro da pasta que contém o arquivo .csproj.
Compile: dotnet build
Execute: dotnet run

**Arquivo de progresso**
O jogo cria o progresso.txt ao lado do executável (pasta bin/Debug/net11.0/) quando uma partida termina.
Na primeira execução esse arquivo não existe, e o jogo mostra “Nenhum progresso salvo. Esta é a sua primeira partida.”
Para simular de novo uma primeira execução, apague o progresso.txt.

**3. Arquitetura do código

3.1 Responsabilidades**
Os modificadores de acesso protegem o estado: em EstadoDoJogo os contadores têm private set e só mudam por métodos (RegistrarErro, RegistrarDicaUsada, ReiniciarTentativas, ColetarChave, AvancarAmbiente); em Puzzle, Resolvido só muda por MarcarComoResolvido(); em FluxoAmbiente e RepositorioProgresso os campos são private.

**3.2 Onde está o estado da partida**
Na classe EstadoDoJogo. Ela guarda EstadoAtual, IndiceAmbienteAtual, TentativasErradas, DicasUsadas, as chaves coletadas e TotalChaves. O status de cada puzzle (Resolvido) fica no próprio Puzzle.

**3.3 Mapa das regras no código

3.4 Ciclo do jogo**
Narrativa (Ovis, Quarto) → Puzzle → Dica (após 3 erros, volta ao Puzzle) → Transicao (chave do Quarto) → Narrativa (Mefis, Sala de Estudos) → Puzzle → Transicao (chave da Sala) → ConfrontoFinal → Fim.

**3.5 Persistência**
Dados salvos: número de partidas concluídas e menor quantidade de dicas usadas em uma partida (recorde).
Formato: progresso.txt com duas linhas (partidas; menor nº de dicas).
Gravação: ao fim da partida, em Jogo.Vitoria().
Recuperação: no início de Jogo.Iniciar(), RepositorioProgresso.Carregar() lê o arquivo e o jogo mostra os valores.
Primeira execução (sem arquivo): o jogo exibe "Nenhum progresso salvo. Esta é a sua primeira partida." e segue normalmente.
Arquivo inválido ou ilegível: é ignorado com aviso e substituído ao final da partida.

**3.6 Código-fonte**

**Program.cs**
using SombrasDaVerdade;


Console.OutputEncoding = System.Text.Encoding.UTF8;


Jogo jogo = new Jogo();
jogo.Iniciar();

**EstadoPartida.cs**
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

**EstadoDoJogo.cs**
namespace SombrasDaVerdade;


// Guarda o estado da partida. É a única fonte da verdade sobre
// em que ponto do jogo o jogador está e o que ele já conquistou.
// Os contadores só mudam por métodos, protegendo as regras.
public class EstadoDoJogo
{
    public const int ERROS_PARA_DICA = 3;
    public const int TOTAL_AMBIENTES = 2;


    public EstadoPartida EstadoAtual { get; set; }
    public int IndiceAmbienteAtual { get; private set; }


    // Erros do puzzle atual (zera ao acertar e ao mudar de ambiente)
    public int TentativasErradas { get; private set; }


    // Total de dicas aceitas na partida inteira
    public int DicasUsadas { get; private set; }


    private readonly string[] chavesColecionadas;
    public int TotalChaves { get; private set; }


    public EstadoDoJogo()
    {
        EstadoAtual = EstadoPartida.Narrativa;
        IndiceAmbienteAtual = 0;
        TentativasErradas = 0;
        DicasUsadas = 0;
        chavesColecionadas = new string[TOTAL_AMBIENTES];
        TotalChaves = 0;
    }


    public void RegistrarErro()
    {
        TentativasErradas++;
    }


    public bool DeveOferecerDica()
    {
        return TentativasErradas >= ERROS_PARA_DICA;
    }


    public void RegistrarDicaUsada()
    {
        DicasUsadas++;
    }


    public void ReiniciarTentativas()
    {
        TentativasErradas = 0;
    }


    public void ColetarChave(string nomeDaChave)
    {
        chavesColecionadas[TotalChaves] = nomeDaChave;
        TotalChaves++;
    }


    public void AvancarAmbiente()
    {
        IndiceAmbienteAtual++;
        ReiniciarTentativas();
    }
}

**Fantasma.cs**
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

**Puzzle.cs**
namespace SombrasDaVerdade;


// Representa um enigma interativo do cenário.
// Responsabilidade: guardar enunciado, resposta, dica e o status "resolvido",
// comparar a resposta do jogador e conduzir as tentativas e a oferta de dica.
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


        Console.WriteLine(Instrucao + "\n");


        while (!Resolvido)
        {
            Console.Write("Digite sua resposta: ");
            string entrada = Console.ReadLine() ?? string.Empty;


            // Entrada vazia: orienta e NÃO conta como erro
            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("Resposta vazia. Digite uma resposta para tentar.");
                continue;
            }


            if (RespostaCorreta(entrada))
            {
                MarcarComoResolvido();
                estado.ReiniciarTentativas();
                Console.WriteLine("Resposta correta.");
                return;
            }


            estado.RegistrarErro();
            Console.WriteLine("Resposta incorreta.");


            if (estado.DeveOferecerDica())
            {
                OferecerDica(estado);
            }
        }
    }


    // Estado Dica: o fantasma oferece ajuda; aceitando ou não, volta ao Puzzle.
    private void OferecerDica(EstadoDoJogo estado)
    {
        estado.EstadoAtual = EstadoPartida.Dica;
        Console.Write("Fantasma: \"Precisa de uma ajudinha?\" (s/n): ");
        string resposta = Console.ReadLine()?.Trim().ToLowerInvariant();


        if (resposta is "s" or "sim")
        {
            estado.RegistrarDicaUsada();
            Console.WriteLine($"Dica: {Dica}");
        }


        estado.EstadoAtual = EstadoPartida.Puzzle;
    }
}

**ObjetoDecorativo.cs**
namespace SombrasDaVerdade;


// Objeto examinável do cenário. Sem puzzle, apenas mostra uma descrição;
// com puzzle, permite que o jogador inicie o enigma associado.
public class ObjetoDecorativo
{
    public string Nome { get; }
    public string Descricao { get; }
    public Puzzle Puzzle { get; }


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

**Ambiente.cs**
namespace SombrasDaVerdade;


// Representa uma fase da casa: um ambiente com seu fantasma, seus objetos
// e seus enigmas. Responsabilidade: guardar os dados da fase e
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

**FluxoAmbiente.cs**
namespace SombrasDaVerdade;


// Conduz um ambiente: diálogo do fantasma, menu de objetos (com validação
// da entrada), puzzles e coleta da chave. Concentra a interação com o console.
public class FluxoAmbiente
{
    private readonly Ambiente ambiente;
    private readonly EstadoDoJogo estado;


    public FluxoAmbiente(Ambiente ambiente, EstadoDoJogo estado)
    {
        this.ambiente = ambiente;
        this.estado = estado;
    }


    public void IniciarDialogo()
    {
        estado.EstadoAtual = EstadoPartida.Narrativa;
        Fantasma fantasma = ambiente.Fantasma;


        Console.WriteLine($"\n=== {ambiente.Nome} ===\n");
        Console.WriteLine($"{fantasma.Nome}: \"{fantasma.Narrativa}\"");
    }


    public void Interagir()
    {
        // Enquanto não resolveu todos os puzzles, continua no ambiente
        while (!ambiente.TodosPuzzlesResolvidos())
        {
            // Examina o ambiente até escolher um puzzle
            Puzzle puzzle = ExaminarObjetos();


            // Ao escolher um puzzle, começa ele
            if (puzzle != null)
            {
                puzzle.ResolverPuzzle(estado);
            }
        }


        Console.WriteLine($"\nTodos os desafios de {ambiente.Nome} foram completados.");
        estado.ColetarChave(ambiente.NomeDaChave);
        Console.WriteLine($"\n-- {ambiente.NomeDaChave} foi coletada --");
    }


    public Puzzle ExaminarObjetos()
    {
        // Objetos sem puzzle ou com puzzle ainda não resolvido
        ObjetoDecorativo[] objetos = Array.FindAll(
            ambiente.ObjetosDecorativos,
            obj => !obj.PossuiPuzzle() || !obj.Puzzle.Resolvido);


        while (true)
        {
            // Mostra os objetos interagíveis
            Console.WriteLine($"\nObjetos que chamam sua atenção no {ambiente.Nome}:");
            for (int i = 0; i < objetos.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {objetos[i].Nome}");
            }


            // Jogador seleciona um objeto
            Console.Write("Escolha um objeto para interagir: ");
            string entrada = Console.ReadLine();


            // Se não estiver na lista, é inválido (roda o loop de novo)
            if (!int.TryParse(entrada?.Trim(), out int escolha) ||
                escolha < 1 ||
                escolha > objetos.Length)
            {
                Console.WriteLine("Opção inválida. Digite o número de um dos objetos listados.");
                continue;
            }


            // Objeto válido: mostra a descrição
            ObjetoDecorativo objeto = objetos[escolha - 1];
            objeto.ExibirDescricao();


            // Sem puzzle: volta ao menu
            if (!objeto.PossuiPuzzle())
            {
                continue;
            }


            // Com puzzle: pergunta se o jogador quer começar
            Console.WriteLine($"Você encontrou um enigma: \"{objeto.Puzzle.Nome}\".");
            Console.WriteLine("(Se iniciado só é possível sair após a conclusão do puzzle.)");
            Console.Write("Deseja começar o puzzle agora? (s/n): ");
            string confirmar = Console.ReadLine()?.Trim().ToLowerInvariant();
            Console.WriteLine("");


            // Se confirmar, devolve o puzzle
            if (confirmar is "s" or "sim")
            {
                return objeto.Puzzle;
            }


            // Se negar, volta ao menu
            Console.WriteLine("Você decide não iniciar o puzzle agora e observa o ambiente novamente.");
        }
    }
}

**RepositorioProgresso.cs**
namespace SombrasDaVerdade;


// Persistência simples em arquivo texto: guarda quantas partidas foram
// concluídas e o menor número de dicas usadas em uma partida (recorde).
public class RepositorioProgresso
{
    private const string NOME_ARQUIVO = "progresso.txt";
    private readonly string caminho;


    public int PartidasConcluidas { get; private set; }


    // -1 significa "ainda sem recorde"
    public int MenorQuantidadeDeDicas { get; private set; }


    public RepositorioProgresso()
    {
        caminho = Path.Combine(AppContext.BaseDirectory, NOME_ARQUIVO);
        PartidasConcluidas = 0;
        MenorQuantidadeDeDicas = -1;
    }


    public bool ExisteRegistro()
    {
        return PartidasConcluidas > 0;
    }


    // Lê o arquivo. Se não existir (primeira execução) ou estiver inválido,
    // mantém os valores iniciais.
    public void Carregar()
    {
        PartidasConcluidas = 0;
        MenorQuantidadeDeDicas = -1;


        if (!File.Exists(caminho))
        {
            return;
        }


        try
        {
            string[] linhas = File.ReadAllLines(caminho);


            if (linhas.Length >= 2 &&
                int.TryParse(linhas[0], out int partidas) &&
                int.TryParse(linhas[1], out int menorDicas) &&
                partidas >= 0)
            {
                PartidasConcluidas = partidas;
                MenorQuantidadeDeDicas = menorDicas;
            }
            else
            {
                Console.WriteLine("Arquivo de progresso inválido. Ele será recriado ao fim da partida.");
            }
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine("Não foi possível ler o progresso salvo.");
        }
    }


    public void RegistrarPartida(int dicasUsadas)
    {
        PartidasConcluidas++;


        if (MenorQuantidadeDeDicas < 0 || dicasUsadas < MenorQuantidadeDeDicas)
        {
            MenorQuantidadeDeDicas = dicasUsadas;
        }
    }


    public void Salvar()
    {
        try
        {
            File.WriteAllLines(caminho, new[]
            {
                PartidasConcluidas.ToString(),
                MenorQuantidadeDeDicas.ToString()
            });
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine("Não foi possível salvar o progresso.");
        }
    }
}

**Jogo.cs**
namespace SombrasDaVerdade;


// Organiza o fluxo geral da partida: monta cada ambiente e executa as fases em ordem.
public class Jogo
{
    private EstadoDoJogo estado;
    private RepositorioProgresso progresso;


    public void Iniciar()
    {
        estado = new EstadoDoJogo();
        progresso = new RepositorioProgresso();
        progresso.Carregar();
        MostrarProgressoAnterior();


        CriarQuarto();


        TransicaoQuartoSalaEstudos();


        CriarSalaEstudos();


        ConfrontoFinal();


        Vitoria();
    }


    private void MostrarProgressoAnterior()
    {
        if (!progresso.ExisteRegistro())
        {
            Console.WriteLine("Nenhum progresso salvo. Esta é a sua primeira partida.");
            return;
        }


        Console.WriteLine($"Partidas concluídas: {progresso.PartidasConcluidas}");
        Console.WriteLine($"Menor número de dicas em uma partida: {progresso.MenorQuantidadeDeDicas}");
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


        var fluxoQuarto = new FluxoAmbiente(quarto, estado);


        fluxoQuarto.IniciarDialogo();
        fluxoQuarto.Interagir();
    }


    private void TransicaoQuartoSalaEstudos()
    {
        estado.EstadoAtual = EstadoPartida.Transicao;
        estado.AvancarAmbiente();
        Console.WriteLine($"\n-- Você destranca a porta, e ao abrir você se depara com uma sala de estudos  --\n");
    }


    private void CriarSalaEstudos()
    {
        var fantasmaSala = new Fantasma(
            nome: "Mefis",
            narrativa: "Hmm um investigador, você até que pode me ser útil...\nMe diga investigador, qual horário que eu bati as botas?"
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
            instrucao: "O relógio parece estar parado há muito tempo, um ponteiro está quase caindo, e o outro parece estar preso no número.\n" + relogioAscii,
            resposta: "1010",
            dica: "Horário do relógio analógico."
        );


        var objetosDecorativos = new[]
        {
            new ObjetoDecorativo("Relógio", "Relógio de pêndulo antigo e quebrado, encostado no canto da sala.", puzzleRelogio)
        };


        var sala = new Ambiente(
            nome: "Sala de Estudos",
            nomeDaChave: "Chave da Sala de Estudos",
            fantasma: fantasmaSala,
            puzzles: new[] { puzzleRelogio },
            objetosDecorativos: objetosDecorativos
        );


        var fluxoSala = new FluxoAmbiente(sala, estado);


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


        // Persistência: grava a partida concluída e o recorde de dicas
        progresso.RegistrarPartida(estado.DicasUsadas);
        progresso.Salvar();
        Console.WriteLine($"Dicas usadas nesta partida: {estado.DicasUsadas}");
        Console.WriteLine($"Partidas concluídas: {progresso.PartidasConcluidas} | Menor nº de dicas: {progresso.MenorQuantidadeDeDicas}");
    }
}

****4. Diagramas**

**4.1 Fluxograma do ciclo do jogo****
O fluxograma mostra o loop de um ambiente (objetos → puzzle → resposta → dica) e a decisão de avançar. Ele corresponde a FluxoAmbiente.Interagir/ExaminarObjetos, Puzzle.ResolverPuzzle e à sequência de Jogo.Iniciar.
Fluxograma Principal: Representa a sequência de execução de Jogo.Iniciar() e a progressão entre os ambientes

Mermaid: [fluxogramaprincipal.md](https://drive.google.com/drive/folders/1tUReOp8alRPA1C8axd8NMRm3cUmLyduj?usp=drive_link)

Fluxograma do ciclo de interação e resolução dos puzzles: Fluxo mais detalhado, baseado nos métodos FluxoAmbiente.Interagir(), ExaminarObjetos() e Puzzle.ResolverPuzzle(). 
Mermaid: [fluxogramaciclo.md](https://drive.google.com/drive/folders/1tUReOp8alRPA1C8axd8NMRm3cUmLyduj?usp=drive_link)

**4.2 Diagrama de classes**
Jogo monta o jogo e delega cada ambiente a um FluxoAmbiente. O fluxo lê as regras pelos objetos de dados (Ambiente, Puzzle) e altera o estado apenas pelos métodos de EstadoDoJogo. RepositorioProgresso é independente do resto das regras.
Mermaid:[ diagramaclasses.md](https://drive.google.com/drive/folders/1tUReOp8alRPA1C8axd8NMRm3cUmLyduj?usp=drive_link)

**5. Verificação**
Caso V1 — Percurso completo do início ao desfecho
Situação inicial: partida nova; sem progresso.txt.
Ação (entradas em ordem): 3, s, 2115, 3, s, Sombra, 1, s, 1010.
Esperado:
Ovis fala; menu lista Papel, Diário, Telefone, Estante.
3 + s + 2115 → "Resposta correta."; o Telefone some do menu.
3 (agora Estante) + s + Sombra → "Resposta correta."; aparece "Chave do Quarto foi coletada".
Transição para a Sala de Estudos; Mefis fala; menu lista só o Relógio.
1 + s + 1010 → "Resposta correta."; "Chave da Sala de Estudos foi coletada".
Confronto final, "FIM DA DEMO" e resumo de partidas/dicas.

**Limitações conhecidas**
A versão entregue tem 2 ambientes (Quarto e Sala de Estudos), 2 fantasmas (Ovis e Mefis) e 3 puzzles (telefone e estante no Quarto; relógio na Sala de Estudos). A lógica é genérica e aceitaria mais ambientes, mas ampliar o jogo está fora do escopo desta entrega. 
A sequência dos ambientes está escrita diretamente em Jogo.Iniciar(); ainda não há um laço que percorra uma lista de ambientes.
Roteiro e diálogos dos fantasmas são provisórios; a escolha nos diálogos (NPCs complexos) está fora do escopo.
Não há save/load no meio da partida; só se grava o resultado ao final.
Não há sistema de sanidade, derrota nem tempo; o jogo só termina com a narrativa.
Cada puzzle tem uma única dica.
progresso.txt fica na pasta do executável (bin/); apagar a pasta bin apaga o progresso.
A comparação de respostas ignora o caractere h (para aceitar 21h15), o que vale também para respostas de texto com essa letra.
Entrada e saída dependem de terminal com UTF-8.

**6. Autoria e uso de IA generativa**
Projeto desenvolvido pelo grupo (Izadora Maria Vitoretti Augusto e Maria Eduarda Nabarro Lima), com base no jogo Sombras da Verdade (Projeto 2, 2025.2). O conceito, a lógica, as regras, estados e o código em C# foram escritos e testados pelo grupo.
Uso de IA generativa declarado: correção ortográfica, verificação de erros nos códigos e nos sistemas lógicos e, nesta entrega, apoio na organização da documentação (README, diagramas e casos de verificação) e na revisão do código, incluindo a sugestão da classe de persistência e dos ajustes de dica e encapsulamento. Todo o código foi revisado e testado pelo grupo em seus devidos computadores.

**Referências**
The 7th Guest — estrutura geral (puzzles, fantasmas, casa assombrada). https://openlibrary.org/works/OL1965719W/The_7th_guest
The Room — observação e manipulação de objetos e resolução de enigmas. https://store.steampowered.com/app/288160/The_Room/?l=brazilian
Layers of Fear — ambientação, iluminação dramática e objetos como pontos de revelação da história. https://store.steampowered.com/app/1946700/Layers_of_Fear/?l=english
Martha is Dead — investigação narrativa e construção do mistério central. https://wiredproductions.com/games/martha-is-dead/


