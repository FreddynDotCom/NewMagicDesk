# NewMagicDesk

Aplicação de linha de comando para Windows voltada ao gerenciamento de dispositivos de áudio. Permite salvar o estado atual de saída, entrada, volume e mudo do sistema como um perfil nomeado, e alternar entre esses perfis a qualquer momento, seja pelo modo interativo ou por comando direto no terminal.

## Motivação

Trocar manualmente entre configurações de áudio no Windows — por exemplo, alternar entre fone de ouvido e caixas de som, ou entre microfones diferentes conforme o contexto de uso do computador — exige navegar pelas Configurações do Windows toda vez. O NewMagicDesk resolve isso permitindo salvar essas combinações como perfis e trocar entre elas com um único comando.

## Funcionalidades

- Captura da configuração de áudio atual (dispositivo de saída, dispositivo de entrada, volume e estado de mudo) e salvamento como perfil nomeado.
- Aplicação de um perfil salvo, restaurando saída, entrada, volume e mudo com uma única chamada.
- Alternância rápida entre o último e o penúltimo perfil utilizado.
- Listagem dos perfis salvos e consulta detalhada de um perfil específico, com opção de exibir os identificadores internos dos dispositivos.
- Ajuste de volume absoluto ou relativo (incremento/decremento) diretamente pela CLI.
- Detecção de aplicativos com saída de áudio configurada manualmente para um dispositivo diferente do padrão do sistema, com aviso ao aplicar um perfil.
- Seleção interativa de perfis por navegação com as setas, usada quando um comando que espera um nome de perfil é chamado sem argumento.
- Autocomplete contextual de comandos e subcomandos enquanto o texto é digitado.
- Modo interativo (menu contínuo) e modo direto (execução de um único comando via argumento de linha de comando).
- Persistência dos perfis em arquivo JSON local, sem dependência de serviços externos.

## Requisitos

- Windows (a manipulação de dispositivos de áudio depende de APIs do Windows Core Audio; o projeto não é multiplataforma).
- .NET 8 SDK, para compilar ou publicar o projeto.

## Instalação

Clone o repositório e restaure as dependências:

```
dotnet restore
```

Para rodar em modo de desenvolvimento:

```
dotnet run
```

### Publicação como executável standalone

O projeto está configurado para gerar um executável único e autocontido (`newmagicdesk.exe`), sem exigir o runtime do .NET instalado na máquina de destino:

```
dotnet publish -c Release -o <pasta-de-destino>
```

Para uso como comando de terminal, adicione a pasta de destino ao PATH do sistema. Um alias adicional (por exemplo, `newmagic`) pode ser criado através de um arquivo `.cmd` que repassa os argumentos para `newmagicdesk.exe`.

## Uso

### Modo interativo

Executar o programa sem argumentos abre um menu contínuo, com banner, autocomplete e navegação por perfis:

```
newmagicdesk
```

### Modo direto

Passar argumentos executa um único comando e encerra o processo, sem abrir o menu interativo:

```
newmagicdesk desk switch trabalho
newmagicdesk desk list
newmagicdesk volume 50
```

### Comandos

| Comando | Aliases | Descrição |
|---|---|---|
| `desk` | `magic` | Gerencia perfis de áudio. |
| `volume` | `vol`, `mute` | Ajusta o volume da saída de áudio atual. |
| `dashboard` | `dash`, `afk` | Exibe o status atual dos dispositivos de áudio. |
| `help` | `?` | Exibe a lista de comandos disponíveis. |
| `exit` | — | Encerra a aplicação (apenas no modo interativo). |

### Subcomandos de `desk`

| Subcomando | Aliases | Descrição |
|---|---|---|
| `store <nome>` | `st` | Salva a configuração de áudio atual com o nome informado. |
| `switch <nome>` | `sw` | Aplica o perfil informado. Sem nome, abre seleção interativa entre os perfis salvos. |
| `default` | — | Aplica o perfil de nome `default`. |
| `delete <nome>` | — | Remove um perfil salvo. |
| `list` | — | Lista os nomes de todos os perfis salvos. |
| `info <nome>` | — | Exibe os detalhes de um perfil (sem identificadores internos). Sem nome, abre seleção interativa. |
| `infoall <nome>` | — | Exibe os detalhes de um perfil, incluindo os identificadores internos dos dispositivos. |
| `toggle` | `tg` | Alterna entre o perfil atual e o último perfil utilizado antes dele. |

### Subcomandos de `volume`

| Uso | Descrição |
|---|---|
| `volume <0-100>` | Define o volume para o valor absoluto informado. |
| `volume +N` / `volume -N` | Ajusta o volume relativamente ao valor atual. |
| `volume mute` / `mute` | Muta a saída de áudio atual. |

O nome reservado `CUSTOM` não pode ser utilizado para salvar um perfil.

## Estrutura do projeto

```
Commands/       Lógica de execução de cada comando (desk, volume, e demais)
Models/         Modelos de dados (perfil de áudio, paleta de cores, informações de comando)
Services/       Serviços de infraestrutura (acesso a áudio, persistência de perfis, banner,
                entrada com autocomplete, controle de operação)
Utils/          Utilitários de console (renderização, progresso, menu de seleção)
JSON/           Gerenciamento de leitura e escrita de arquivos de configuração
GlobalConfigs.cs   Configurações globais e definição dos comandos disponíveis para autocomplete
Program.cs         Ponto de entrada e roteamento de comandos
```

## Persistência

Os perfis são armazenados em formato JSON, em:

```
%AppData%\NewMagicDesk\audio_profiles.json
```

Cada perfil contém o nome, os identificadores e nomes dos dispositivos de saída e entrada, o volume, o estado de mudo e, quando aplicável, os aplicativos identificados com saída de áudio configurada manualmente para um dispositivo diferente do padrão.

## Limitações conhecidas

- O Windows não expõe uma API pública estável para alterar programaticamente o dispositivo de saída de um aplicativo específico em execução. Quando um perfil salvo contém aplicativos com saída configurada manualmente (via Configurações > Som > Volume do app), a aplicação apenas identifica e avisa sobre essa configuração; o ajuste em si continua sendo manual.
- Dependência de bibliotecas de interoperabilidade com o Core Audio do Windows restringe a execução da aplicação ao Windows.

## Dependências

- [Spectre.Console](https://spectreconsole.net/) — renderização de interface no terminal (tabelas, barras de progresso, markup colorido).
- [AudioSwitcher.AudioApi.CoreAudio](https://github.com/xenolightning/AudioSwitcher) — interoperabilidade com a API de áudio do Windows.

## Licença

Não definida.
