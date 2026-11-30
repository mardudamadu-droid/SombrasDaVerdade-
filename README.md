Sombras da Verdade
Jogo narrativo de investigação e escape room, desenvolvido em C# para a disciplina de Lógica e Programação do curso de Design de Jogos da Univali – Florianópolis, como entrega M3 (2026.2).

O jogador controla um investigador aposentado que fica preso na própria casa após reunir evidências de um caso de assassinato. Para escapar, precisa investigar os ambientes, examinar objetos, resolver enigmas e descobrir o que aconteceu com os jovens mortos na casa.
1. Apresentação do projeto
Integrantes
- Izadora Maria Vitoretti Augusto
- Maria Eduarda Nabarro Lima
Esta implementação é uma adaptação em C# (console) do jogo-base Sombras da Verdade, desenvolvido no Projeto 2 (2025.2) por Gianluca Zanetti, Paulo Almeida, Maria Eduarda Nabarro Lima, Vitor Censi e Vitor Luna.
Links do projeto
- Versão do jogo no itch.io
- Repositório no GitHub
- Arquivos do projeto (Drive)
2. Conceito e objetivo
O jogo combina investigação narrativa e desafios de escape room. Um fantasma informa ao investigador que, para escapar de um possível fim cruel, ele precisa descobrir o que aconteceu com os jovens mortos naquela casa, vítimas do próprio pai, um médico obcecado por modificações corporais.

Em cada ambiente, um fantasma apresenta parte da história e pistas relacionadas aos enigmas. Ao resolver todos os puzzles de um ambiente, o jogador coleta automaticamente a chave correspondente e avança para a próxima etapa. A demonstração termina com um confronto narrativo contra o assassino.

Objetivo do jogador: examinar os objetos disponíveis, resolver os puzzles de cada ambiente, obter as chaves e avançar até o desfecho.
3. Funcionamento do jogo
A versão M3 contém:
- 2 ambientes: Quarto e Sala de Estudos;
- 2 fantasmas: Ovis e Mefis;
- 3 puzzles: telefone e estante no Quarto; relógio na Sala de Estudos;
- Sistema de tentativas e dicas: respostas incorretas são contabilizadas. Ao atingir três erros, o fantasma oferece uma dica. A dica só é exibida e contabilizada quando o jogador aceita;
- Coleta automática de chaves: todos os puzzles do ambiente precisam ser resolvidos para que a chave seja coletada;
- Finalização: após a Sala de Estudos, o jogo apresenta o confronto final e encerra a demonstração.
Ambientes e desafios
Ambiente	Fantasma	Objetos com puzzles	Respostas esperadas
Quarto	Ovis	Telefone e estante	2115 e Sombra
Sala de Estudos	Mefis	Relógio	1010


As respostas são comparadas após normalização: o programa ignora maiúsculas e minúsculas, espaços, : e h. Por isso, por exemplo, 21h15, 21:15 e 2115 são aceitos como equivalentes.
Comandos básicos
Situação	Entrada do jogador
Menu de objetos	Digitar o número do objeto e pressionar Enter.
Confirmação para iniciar um puzzle	Digitar s ou sim para iniciar; n para voltar ao menu.
Resolução de puzzle	Digitar a resposta solicitada.
Oferta de dica	Digitar s ou sim para receber a dica; n para continuar sem ela.


Entradas inválidas no menu e respostas vazias recebem uma mensagem de orientação e não alteram o estado da partida nem contabilizam um erro, no caso da resposta vazia.
4. Fluxo da partida
O fluxo segue a sequência abaixo:
1. O jogo apresenta a narrativa de Ovis no Quarto.
2. O jogador examina os objetos e inicia os puzzles disponíveis.
3. Ao resolver todos os puzzles do Quarto, a chave é coletada automaticamente.
4. O jogo realiza a transição para a Sala de Estudos, onde Mefis apresenta a próxima etapa.
5. O jogador resolve o puzzle do relógio e recebe automaticamente a chave da Sala de Estudos.
6. O jogo apresenta o confronto final e encerra a demonstração.
```mermaid
flowchart TD
    A[Início e narrativa de Ovis] --> B[Examinar objetos do Quarto]
    B --> C[Resolver puzzles do Quarto]
    C --> D{Todos os puzzles resolvidos?}
    D -- Não --> B
    D -- Sim --> E[Coletar chave do Quarto]
    E --> F[Transição para a Sala de Estudos]
    F --> G[Narrativa de Mefis]
    G --> H[Resolver puzzle do relógio]
    H --> I[Coletar chave da Sala de Estudos]
    I --> J[Confronto final]
    J --> K[Fim da demonstração]
```
5. Arquitetura do código
O código é organizado em classes com responsabilidades distintas. A classe Jogo coordena a sequência da partida; FluxoAmbiente concentra a interação com o console em cada ambiente; Puzzle controla a resolução dos enigmas; e EstadoDoJogo mantém as informações gerais da partida.
Responsabilidades das classes
Classe / arquivo	Responsabilidade
Program.cs	Ponto de entrada: configura a saída do console para UTF-8, cria Jogo e chama Iniciar().
Jogo	Organiza o fluxo geral, cria os ambientes, conduz as transições, apresenta o confronto final e encerra a partida.
FluxoAmbiente	Conduz o diálogo do fantasma, exibe o menu de objetos, valida entradas e mantém a interação até que todos os puzzles do ambiente sejam resolvidos.
Puzzle	Guarda enunciado, resposta, dica e status de resolução; verifica respostas, contabiliza erros e oferece dicas.
EstadoDoJogo	Mantém o estado atual, o índice do ambiente, as tentativas erradas, as dicas utilizadas e as chaves coletadas.
Ambiente	Reúne os dados de cada fase: nome, fantasma, puzzles, objetos e chave correspondente. Também verifica se todos os puzzles foram resolvidos.
Fantasma	Guarda o nome e a narrativa de abertura do personagem não jogável.
ObjetoDecorativo	Representa um objeto examinável, que pode ter um puzzle associado ou apenas apresentar uma descrição.
RepositorioProgresso	Lê e grava o arquivo progresso.txt, mantendo o número de partidas concluídas e o recorde de menor quantidade de dicas.
EstadoPartida	Enum que identifica os estados Narrativa, Puzzle, Dica, Transicao, ConfrontoFinal e Fim.


Estado da partida e regras
EstadoDoJogo concentra as informações gerais da partida. Os contadores de tentativas, dicas e chaves possuem private set e são atualizados por métodos próprios, como RegistrarErro(), RegistrarDicaUsada(), ReiniciarTentativas(), ColetarChave() e AvancarAmbiente().

O status Resolvido de cada enigma fica na própria classe Puzzle e é alterado pelo método MarcarComoResolvido().
Regra	Condição	Efeito	Implementação principal
Resposta correta	A resposta normalizada coincide com a resposta cadastrada.	O puzzle é marcado como resolvido e as tentativas erradas são zeradas.	Puzzle.RespostaCorreta() e Puzzle.ResolverPuzzle()
Resposta incorreta	A resposta não está vazia e não corresponde à resposta cadastrada.	O contador de tentativas erradas aumenta.	Puzzle.ResolverPuzzle() e EstadoDoJogo.RegistrarErro()
Oferta de dica	O contador de erros atinge três ou mais.	O estado passa para Dica; se o jogador aceitar, a dica é exibida e DicasUsadas aumenta.	Puzzle.OferecerDica() e EstadoDoJogo.DeveOferecerDica()
Coleta da chave	Todos os puzzles do ambiente estão resolvidos.	A chave do ambiente é registrada automaticamente.	Ambiente.TodosPuzzlesResolvidos() e FluxoAmbiente.Interagir()
Avanço de ambiente	A etapa atual foi concluída.	O índice do ambiente avança e o contador de tentativas é zerado.	Jogo.TransicaoQuartoSalaEstudos() e EstadoDoJogo.AvancarAmbiente()
Encerramento e registro	O confronto final é concluído.	O estado passa para Fim; a partida e o recorde de dicas são registrados.	Jogo.Vitoria() e RepositorioProgresso


Ciclo de estados
Narrativa → Puzzle → Dica (quando oferecida; depois retorna a Puzzle) → Transicao → próxima Narrativa → Puzzle → Transicao → ConfrontoFinal → Fim.
6. Persistência de progresso
O jogo utiliza o arquivo de texto progresso.txt para armazenar informações entre execuções. São registrados:
- número de partidas concluídas;
- menor quantidade de dicas utilizadas em uma partida.
O arquivo contém duas linhas: a primeira registra as partidas concluídas e a segunda, o menor número de dicas utilizado em uma partida. A leitura ocorre no início do jogo e a gravação acontece ao final da partida, em Jogo.Vitoria().

Na primeira execução, quando o arquivo ainda não existe, o jogo informa que não há progresso salvo. Caso o arquivo esteja inválido ou não possa ser lido, o programa apresenta um aviso e continua a execução. O registro é gravado novamente ao final da partida.

O arquivo é criado na pasta de saída do executável, normalmente bin/Debug/net8.0/ em uma execução de desenvolvimento com a configuração Debug. Para simular uma primeira execução, remova o arquivo progresso.txt dessa pasta.

Observação: a persistência registra resultados ao final da partida. Não existe salvamento e carregamento do estado durante uma partida em andamento.
7. Como compilar e executar
Requisitos
- .NET SDK 8.0, para o projeto configurado com net8.0;
- Windows, macOS ou Linux;
- terminal com suporte a UTF-8;
- nenhuma dependência externa: o jogo utiliza a biblioteca padrão do .NET.
Execução
1. Baixe ou clone o repositório e abra a pasta do projeto.
2. Abra um terminal na pasta que contém o arquivo .csproj.
3. Compile o projeto:
   dotnet build
4. Execute o jogo:
   dotnet run
O programa configura Console.OutputEncoding para UTF-8. Caso caracteres acentuados sejam exibidos incorretamente, verifique a configuração de codificação do terminal utilizado.
8. Verificação da implementação
Foram descritos três casos de verificação para conferir o fluxo e as regras implementadas. São verificações manuais por entradas no console, não testes automatizados.
Caso V1 — Percurso completo do início ao desfecho
Situação inicial: partida nova, sem arquivo progresso.txt.

Entradas, em ordem: 3, s, 2115, 3, s, Sombra, 1, s, 1010.

Resultado esperado: Ovis apresenta a narrativa; o jogador resolve os puzzles do Quarto; a chave é coletada; ocorre a transição para a Sala de Estudos; Mefis apresenta a etapa seguinte; o puzzle do relógio é resolvido; a segunda chave é coletada; e o jogo apresenta o confronto final, a mensagem FIM DA DEMO e o resumo de partidas e dicas.
Caso V2 — Entrada inválida e ação bloqueada
Verifica se entradas inválidas no menu, resposta vazia e recusa de um puzzle não alteram indevidamente o estado da partida. Também verifica a oferta de dica após três respostas incorretas: ao recusar a dica, ela não é exibida nem contabilizada; em uma tentativa incorreta posterior, a oferta pode aparecer novamente. Quando aceita, a dica é exibida e o contador de dicas utilizadas aumenta.
Caso V3 — Persistência entre execuções
Verifica a criação do progresso.txt ao concluir a primeira partida, a leitura dos dados na execução seguinte e a atualização do recorde de dicas. Também verifica o comportamento diante de um arquivo com conteúdo inválido: o jogo apresenta um aviso, continua e grava um novo registro ao final da partida.
9. Ajustes realizados da M2 para a M3
- Associação opcional de puzzles aos objetos do cenário por meio de ObjetoDecorativo.Puzzle.
- Separação da interação de cada ambiente na classe FluxoAmbiente.
- Validação de entradas inválidas no menu e de respostas vazias.
- Oferta de dicas após três erros, com contabilização apenas quando o jogador aceita.
- Inclusão da persistência de partidas concluídas e do recorde de dicas em progresso.txt.
- Inclusão de ConfrontoFinal e Fim na enumeração oficial de estados da partida.
- Remoção da constante fixa de quantidade de puzzles por ambiente. Cada ambiente verifica a conclusão usando TodosPuzzlesResolvidos(), permitindo quantidades diferentes de enigmas.
10. Limitações conhecidas
- A versão entregue contém somente dois ambientes, dois fantasmas e três puzzles. A lógica permite organizar ambientes com quantidades diferentes de puzzles, mas a ampliação do conteúdo não faz parte do escopo desta entrega.
- A sequência dos ambientes está definida diretamente em Jogo.Iniciar(); ainda não existe um laço que percorra uma lista de ambientes.
- O roteiro e os diálogos dos fantasmas são provisórios. Escolhas complexas de diálogo e NPCs com interações ramificadas não fazem parte desta versão.
- Não há salvamento ou carregamento durante a partida; apenas os resultados são registrados ao final.
- Não há sistema de sanidade, tempo ou derrota. A partida termina conforme o fluxo narrativo.
- Cada puzzle possui uma única dica.
- A normalização das respostas remove o caractere h de qualquer entrada. Isso permite aceitar horários como 21h15, mas também pode afetar respostas textuais que contenham essa letra.
- O arquivo progresso.txt fica na pasta de saída do executável. Apagar essa pasta também remove o arquivo de progresso.
- A entrada e a saída de texto dependem de um terminal configurado para UTF-8.
11. Autoria e uso de IA generativa
Projeto desenvolvido por Izadora Maria Vitoretti Augusto e Maria Eduarda Nabarro Lima, com base no jogo Sombras da Verdade (Projeto 2, 2025.2).

O conceito, a lógica, as regras, os estados e o código em C# foram elaborados e testados pelo grupo. O uso de IA generativa foi declarado para correção ortográfica, verificação de erros nos códigos e nos sistemas lógicos, apoio à organização da documentação (README, diagramas e casos de verificação) e revisão do código, incluindo sugestões relacionadas à classe de persistência, ao sistema de dicas e ao encapsulamento. Todo o código foi revisado e testado pelo grupo.
12. Referências
- The 7th Guest — referência de estrutura geral, puzzles, fantasmas e casa assombrada. Open Library
- The Room — referência de observação e manipulação de objetos e resolução de enigmas. Steam
- Layers of Fear — referência de ambientação, iluminação dramática e uso de objetos como pontos de revelação da história. Steam
- Martha is Dead — referência de investigação narrativa e construção do mistério central. Wired Productions
- Projeto-base da disciplina — Jogo Textual | Lógica de Programação. Documentação do professor
