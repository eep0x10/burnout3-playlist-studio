# Burnout 3 Playlist Studio

**Monte sua trilha. Organize sua biblioteca. Leve suas playlists ao Takedawn.**

[![Compilação Windows](https://github.com/eep0x10/burnout3-playlist-studio/actions/workflows/build.yml/badge.svg)](https://github.com/eep0x10/burnout3-playlist-studio/actions/workflows/build.yml)

**Playlist Studio 1.4.0 • Windows x64 • Takedawn 0.3.1**

Abra o painel com **F8** durante uma partida de Burnout 3. Crie playlists, importe links e acompanhe o preparo dos MP3s. O próprio jogo reproduz a trilha escolhida no **EA GAMES TRAX**.

[Baixar o portable](https://github.com/eep0x10/burnout3-playlist-studio/releases/latest) · [English](README.md) · [Sincronização](docs/SYNC.md) · [Atualizações](docs/UPDATES.md)

## Do desktop à pista

1. Extraia **todo o ZIP** em uma pasta com permissão de gravação. Mantenha `Launch-Takedawn.vbs` ao lado de `BurnoutPlaylistStudio.exe`. O portable já inclui o runtime .NET.
2. Abra o Studio, clique em **Criar atalho** e selecione seu `Takedawn.exe`. Para escolher uma trilha inicial, use **Nova playlist → Importar → Usar no jogo** com o jogo fechado.
3. Abra **Takedawn + Playlist Studio** pelo desktop. O atalho sincroniza a seleção antes da partida, inicia o Studio minimizado e o fecha ao sair do jogo. Também funciona com a biblioteca vazia.

## Como usar o painel F8

Pause o jogo e pressione **F8** com o Takedawn em primeiro plano. O painel é uma janela do Studio sobre o jogo. Ele não pausa a corrida automaticamente.

| 1 · Escolha ou crie uma playlist | 2 · Acompanhe a preparação |
| --- | --- |
| ![Painel F8 com seleção de playlist e comandos de importação](docs/screenshots/f8-panel.png) | ![Sincronização no painel F8 com progresso e opção de cancelar](docs/screenshots/f8-sync.png) |
| Use **Nova playlist** ou escolha uma lista no topo. **Importar link / MP3** abre o diálogo de importação. | Cole o link de uma playlist pública do YouTube ou Spotify, ou escolha arquivos locais. O download começa automaticamente. |

*Capturas do painel real com dados de demonstração, fora do jogo. O portable começa sem músicas.*

- **Atualizar** consulta a origem vinculada. O Spotify fornece nomes e artistas. O Studio procura versões no YouTube, que podem ser diferentes da gravação original. Se a lista vier incompleta, as faixas ausentes são preservadas.
- **Usar no jogo** prepara a pasta e mostra o nome da versão pronta. **Esc** ou **F8** volta ao jogo. Você pode acompanhar a preparação ao abrir o painel de novo.
- **Remover playlist** pede confirmação. A limpeza dos arquivos em uso espera o jogo fechar. Para reordenar faixas, editar metadados ou corrigir uma versão, abra o editor completo.

### Como trocar a trilha sem sair do jogo

**Lista já carregada** — Abra **Driver Details → Settings → EA GAMES TRAX**. Pressione **X** até aparecer a playlist e confirme com **A**.

**Lista nova ou alterada** — Abra **F1 → Audio → Custom music folder**, entre em `Trax` e selecione a subpasta indicada pelo painel. Se já estiver dentro de outra playlist, suba um nível com `..`. Confirme em **Use this folder**, volte ao jogo e selecione a trilha com **X** e **A** no EA GAMES TRAX. A música em andamento pode terminar antes da troca.

**F8 não apareceu?** Verifique se o Studio está aberto e experimente o modo janela ou sem bordas. Abrir só o executável do jogo pula o iniciador. O foco do painel e a reprodução durante corridas ainda precisam de validação em jogo.

## Sincronização antes de jogar

![Janela de sincronização antes de iniciar o Takedawn](docs/screenshots/prelaunch-sync.png)

Use o link da playlist para manter a origem. Em listas antigas, use **Fonte…**. A primeira preparação baixa yt-dlp, FFmpeg, ffprobe e Deno para `tools/`. É preciso internet e espaço livre. Cancelar interrompe a abertura. Uma resposta parcial pede confirmação. Se a atualização falhar e a cópia local passar na verificação, você pode abrir o jogo com ela.

Na versão 0.3.1 do Takedawn, o atalho organiza as listas prontas em `data/Trax/`, uma trilha por pasta. Apenas a selecionada toca. As revisões anteriores ficam disponíveis enquanto o jogo usa os arquivos. Evite editar os MP3s nessa pasta, pois podem compartilhar dados com o cache. Consulte os [limites de sincronização](docs/SYNC.md).

## Atualizações automáticas do programa

Na **versão 1.3.0+**, o gerenciador consulta novas versões estáveis no GitHub, verifica o pacote e se atualiza quando estiver seguro fechar. **Playlists, músicas, ferramentas e configurações são preservadas.** No editor ocioso, ele pode reiniciar; acompanhando o jogo, aguarda o fechamento normal e não reabre a janela. A sincronização antes da corrida continua sem instalar versões do programa.

Use **Atualizações** no rodapé para desativar o automático, consultar o estado ou **Verificar e instalar** manualmente. Sem internet, o editor continua funcionando. A troca mantém backup dos arquivos do programa e tenta reverter falhas. [Como funciona e recuperação](docs/UPDATES.md).

![Opção de atualizações automáticas e verificação manual, com resposta de demonstração sem rede](docs/screenshots/updates.png)

## Abrir e fechar junto com o Takedawn

Na versão **1.1.3 ou mais recente**, o próprio gerenciador cria o atalho:

1. Extraia toda a pasta do portable e abra `BurnoutPlaylistStudio.exe`.
2. Clique em **Criar atalho** e escolha o `Takedawn.exe` instalado no seu PC.
3. Use **Takedawn + Playlist Studio**, criado na Área de Trabalho. O gerenciador abre minimizado com os avisos ativos e fecha quando você sair do jogo. Criar o atalho não abre o jogo.

![Botão Criar atalho no cabeçalho do gerenciador, com biblioteca de demonstração](docs/screenshots/shortcut.png)

Se já existir um atalho com esse nome, o aplicativo pede confirmação antes de substituí-lo. Se mover o jogo ou o portable, clique em **Criar atalho** novamente para atualizar os caminhos.

### Alternativa manual (1.1.2 ou mais recente)

O pacote inclui `Launch-Takedawn.vbs`. Se preferir configurar por conta própria:

1. Extraia o ZIP e mantenha `Launch-Takedawn.vbs` na mesma pasta de `BurnoutPlaylistStudio.exe`.
2. Na Área de Trabalho, clique com o botão direito → **Novo → Atalho**.
3. Em **Digite o local do item**, cole o comando abaixo, trocando os dois caminhos pelos locais do seu gerenciador e do seu `Takedawn.exe`. Preserve as aspas:

   ```text
   %SystemRoot%\System32\wscript.exe "C:\Jogos\Playlist Studio\Launch-Takedawn.vbs" "C:\Jogos\Takedawn\Takedawn.exe"
   ```

4. Nomeie o atalho como **Takedawn + Playlist Studio**. Se desejar, em **Propriedades → Alterar ícone**, selecione o `Takedawn.exe`.
5. Use esse atalho para jogar. Ele abre o gerenciador **minimizado**, habilita **Aviso da música no jogo** e inicia o Takedawn. Se o gerenciador já estiver aberto, reutiliza a instância da mesma pasta de dados.
6. Ao fechar o Takedawn, o gerenciador fecha automaticamente. Downloads e outras operações em andamento são cancelados e aguardam a limpeza antes de sair; o gerenciador não é encerrado à força.

Para editar playlists sem abrir o jogo, abra **`BurnoutPlaylistStudio.exe` diretamente**. Para jogar com o ciclo automático de abertura e fechamento, use o atalho acima; abrir apenas `Takedawn.exe` não ativa essa integração. O gerenciador acompanha o processo iniciado pelo atalho, inclusive se já estava aberto antes.

Não dê duplo clique no `.vbs` sem configurar o caminho do jogo. Use pastas sem `%` no nome. Se mover o portable ou o jogo, atualize o destino do atalho. O lançador usa o Windows Script Host (`wscript.exe`); em PCs onde ele estiver desativado, abra os dois aplicativos manualmente. Nada é instalado na inicialização do Windows. [Detalhes e limites do aviso](docs/NOW_PLAYING.md).

## Aviso ao trocar de música

Mantenha o gerenciador aberto e marque **Aviso da música no jogo**. Um popup com título e artista aparece no canto inferior esquerdo quando um MP3 gerenciado é detectado no Takedawn em primeiro plano. Pode minimizar o gerenciador. **Testar aviso** mostra uma prévia identificada como demonstração, sem abrir o jogo.

**Abrir os dois com um clique:** `Launch-Takedawn.vbs` abre o gerenciador minimizado com os avisos ativos e inicia o jogo. Na versão 1.1.2, também fecha o gerenciador ao sair do jogo, aguardando a limpeza de operações em andamento. [Como configurar o atalho](docs/NOW_PLAYING.md#start-together-with-takedawn-111).

É um aviso externo no estilo do jogo, sem alterar o HUD nativo, os saves ou o executável. A detecção consulta apenas os arquivos gerenciados abertos pelo Takedawn, sem capturar memória nem habilitar diagnóstico completo. Pode levar um ou dois segundos e não confirma audibilidade ou pausa. A aparência sobre o jogo em tela cheia ainda depende de teste do usuário. [Detalhes e limites](docs/NOW_PLAYING.md).

![Prévia do aviso, com dados de demonstração e fora do jogo](docs/screenshots/now-playing-preview.png)

## Sua biblioteca

![Biblioteca e player](docs/screenshots/library.png)

- Criar, renomear e remover playlists; adicionar e remover faixas.
- Filtrar músicas e alterar a ordem com ↑ / ↓.
- Editar título, artista e álbum; a preparação das alterações ocorre automaticamente.
- Escolher uma correspondência do YouTube quando a primeira versão não for a desejada.
- Acompanhar processamento, cancelar e tentar novamente uma faixa que falhou.
- Ouvir MP3s, pausar, avançar, voltar, ajustar posição e volume.
- Consultar letras sincronizadas ou simples quando disponíveis no LRCLIB.

| Adicionar músicas | Editar metadados |
| --- | --- |
| ![Importar](docs/screenshots/import.png) | ![Editar faixa](docs/screenshots/edit-track.png) |

## Importações

| Entrada | Comportamento |
| --- | --- |
| `Artista - Título` | Uma faixa por linha; busca áudio no YouTube. |
| Link de vídeo do YouTube | Usa o vídeo informado. |
| Playlist do YouTube | Importa entradas disponíveis. |
| Playlist pública do Spotify | Lê nomes e artistas visíveis; busca áudio no YouTube. |
| CSV / texto | Alternativa para listas indisponíveis pela página pública. |
| Arquivos locais | Prepara uma cópia em MP3; preserva os originais. |

O Spotify **não fornece áudio ao aplicativo**: nomes e artistas são usados para buscar uma correspondência no YouTube. A página pública pode omitir entradas e não permite confirmar integralidade; o aplicativo informa essa limitação e preserva faixas ausentes. O acesso completo pela API oficial exige autorização compatível; veja [sincronização](docs/SYNC.md).

CSV aceita vírgula ou ponto e vírgula, com cabeçalhos `Title`, `Artist`, `Album` (também reconhece `Track Name`, `Artist Name(s)` e `Album Name`). Exemplo:

```csv
Title,Artist,Album
Minha faixa,Meu artista,Minha playlist
```

## Integração com o Takedawn

Formato de músicas customizadas do Takedawn:

- Cada subpasta da raiz é um soundtrack; até **100 soundtracks** e **500 músicas por soundtrack** no jogo.
- Arquivos recebem números para preservar a ordem.
- Títulos no jogo têm limite de **31 caracteres Latin-1**. A biblioteca mantém os nomes completos.
- Configurações ficam em `%APPDATA%\Takedawn\settings.toml`. A seleção automática exige **0.2.1+**; o aplicativo detecta a versão antes de configurar esse recurso.
- Também é possível selecionar a raiz em **F1 → Audio → Custom music folder**.

As letras ficam no gerenciador e em `.lrc` / `.txt`. **Não há integração de letras na tela do jogo.** A versão 0.2.0 exige selecionar a playlist no menu a cada execução. Música de split screen e outros modos depende das opções e suporte do próprio jogo.

A sincronização identifica seus arquivos por manifesto e hash, preservando arquivos desconhecidos ou modificados manualmente. Backups ficam em `PlaylistStudio-Backups`, ao lado da raiz de músicas. ROMs e saves não são alterados.

Alterações na playlist ativa geram uma atualização da cópia do jogo quando ele estiver fechado. Exclusões limpam somente arquivos identificados como gerenciados pelo aplicativo; arquivos originais, de terceiros ou alterados manualmente continuam preservados. Trabalho pendente é mantido para nova tentativa.

Referências: [músicas customizadas](https://github.com/xenophobentx/takedawn/blob/v0.3.1/docs/custom-music.md), [seleção na inicialização](https://github.com/xenophobentx/takedawn/blob/v0.3.1/src/game/soundtrack_start.h) e [atualizações oficiais](https://github.com/xenophobentx/takedawn/releases).

## Portable e privacidade

Mova estas pastas junto com o executável:

```text
BurnoutPlaylistStudio.exe
Launch-Takedawn.vbs
data/       biblioteca, áudio preparado, letras e fila
tools/      ferramentas e manifesto de verificação
```

Não exige administrador nem instala dependências globalmente. O primeiro preparo inclui downloads grandes, especialmente FFmpeg. Músicas exportadas ficam na pasta escolhida e não se movem junto com o EXE.

Buscas e áudio acessam YouTube; letras acessam LRCLIB; importação Spotify acessa Spotify; ferramentas vêm de GitHub e Gyan. Não há telemetria própria. Use conteúdo que você tenha autorização para baixar e utilizar.

## Limites e problemas comuns

- **Vídeo indisponível / login / bloqueio:** escolha outra versão ou importe arquivo local. O aplicativo não contorna DRM, CAPTCHA ou restrições de conta.
- **Correspondência errada:** use **Escolher versão** e confira título, artista e duração.
- **Letra ausente:** o MP3 continua funcionando. Nem toda música possui letra ou timestamps no provedor.
- **Spotify parcial:** importe os nomes por CSV/texto.
- **Jogo não mostra músicas:** confira a raiz, selecione o soundtrack no EA GAMES TRAX e reinicie o jogo.
- **Ferramentas não preparam:** confira internet e permissão de gravação. Downloads são verificados antes da execução.
- **Limites por faixa:** até 30 minutos e aproximadamente 250 MB por download; o jogo possui os limites acima.

## Desenvolvimento

Requer Windows e **.NET SDK 10**:

```powershell
dotnet run --project Tests/Burnout3.PlaylistStudio.Tests.csproj -c Release
dotnet run --project AppTests -c Release
dotnet run --project UpdaterTests -c Release
./build.ps1
```

O resultado self-contained `win-x64` fica em `dist/`. `App/` contém WinForms; `Core/` contém biblioteca, importações, fila e instalação. Os testes usam pastas temporárias e configuração isolada. Para abrir uma biblioteca de teste:

```powershell
./dist/BurnoutPlaylistStudio.exe --data C:/Demo/Studio/data --config C:/Demo/Studio/settings.toml
```

Configure a pasta de músicas separadamente nessa biblioteca de teste.

## Licença

Aplicativo sob [MIT](LICENSE). Veja [avisos de terceiros](THIRD_PARTY_NOTICES.md). Projeto independente, sem afiliação à EA, Criterion, Spotify, YouTube ou equipe do Takedawn. Não inclui jogo, ROM, músicas comerciais ou letras de terceiros.
