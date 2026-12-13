# Leitura estática do WAIUA

Revisão [cd658cb](https://github.com/soneliem/waiua/tree/cd658cb2643138d3af04cdea20f00fe86242a568). Caminhos abaixo relativos a WAIUA/. O original não foi executado.

App.xaml.cs 66–71 registra uma instância principal e cria os modelos das telas sob demanda. MainWindow.xaml.cs atribui MainViewModel ao contexto. ViewModels/MatchViewModel.cs 28–30 e 69–103 usa um relógio de um segundo para decrementar a contagem. Fora da pré-partida o intervalo passa a 120 segundos. Em deathmatch ou com mais de dez jogadores, divide a lista ao meio. Nos demais casos usa TeamId.

```mermaid
sequenceDiagram
participant T as DispatcherTimer
participant V as MatchViewModel
participant L as LiveMatch
T->>V: UpdateTimersAsync
V->>L: LiveMatchChecksAsync
alt Disponível
V->>L: LiveMatchOutputAsync
L-->>V: Lista e progresso
V->>V: Separar equipes
else Ausente
V->>T: Stop
V->>V: GoHomeEvent
end
```

Helpers/LiveMatch.cs 123–270 reúne contexto de temporada e presença e monta jogadores por fase. Objects/CustomObjects.cs 147–160 agrega objetos de exibição no jogador. Consulte [inventário](PROJECT_STRUCTURE.md), [dependências](DEPENDENCIES.md) e [modelos](DATA_MODELS.md).

## Revisão de qualidade

|Prioridade|Evidência em ViewModels/MatchViewModel.cs|Efeito possível e correção|
|---|---|---|
|Alta|146–149 captura vazia|Falhas invisíveis. Informar estado e registrar tipo de erro sem dados pessoais.|
|Alta|69–78 evento assíncrono sem trava local|Uma atualização lenta pode coincidir com a próxima. Serializar e cancelar na saída.|
|Média|158–165 UpdateStats async void com espera em série|Chamador não consegue aguardar conclusão. Retornar Task e limitar concorrência.|
|Baixa|155 GC.Collect|Pausa forçada. Remover e comparar latência com perfil de memória.|

## Orbit

```mermaid
classDiagram
MainWindow --> Session
Session --> IMatchProvider
Demo ..|> IMatchProvider
Session --> Preferences
Session --> Row
Demo --> Player
Player *-- Game
```

MainWindow bloqueia o seletor durante a carga e cancela ao fechar. Session.Change só publica o resultado depois de verificar o cancelamento. Demo guarda dados em memória por cenário. Session.Rows projeta o estado para a tela. A navegação fica no code-behind. As preferências ficam em JSON. Esta versão usa injeção por construtor e dois projetos de produção.

## Compatibilidade

Segundo a [política oficial](https://developer.riotgames.com/docs/valorant), consultar estatísticas adversárias antes da partida é um caso não aprovado. O compartilhamento de dados pessoais exige adesão via Riot Sign On. A política também restringe orientação em tempo real que altere decisões imediatas. Histórico pessoal real dependeria de aprovação e integração autorizada. Nenhuma consulta real foi implementada.

|Recurso original|Orbit|
|---|---|
|Rank, RR, nível, agente, grupo e últimas três variações|Simulados|
|Histórico de ranks por ato, skins, imagens, atualizador|Ausentes|
|Partida automática|Cenário escolhido manualmente|
|Tradução|PT e EN, nomes de ranks em inglês|
