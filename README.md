# Orbit 0.1 • prévia para Windows x64

Orbit is an offline Windows prototype for reviewing simulated VALORANT matches. All data is fictional. It does not connect to Riot services or access the game client.

O Orbit permite explorar perfis e históricos de partidas simuladas. Para compilar a partir do código-fonte, consulte a secção Desenvolvimento.

Se tiver o pacote binário, extraia o ZIP e execute Orbit.Desktop.exe no Windows 10 ou 11 x64. O runtime acompanha o executável. O binário de desenvolvimento não tem assinatura digital.

Abra Partida, escolha Em partida no seletor superior e clique em um jogador. Histórico e Resumo acompanham a seleção. A e B indicam equipes, #01 indica dupla. A barra indica RR. Mude o cenário para Dados parciais e selecione Aurora para ver o histórico ausente. Mude para inglês no rodapé e reabra o programa para conferir a persistência em %LOCALAPPDATA%/Orbit/settings.json.

A simulação é manual e usa dados fictícios fixos. Não requer conta, jogo ou internet. A seleção de agentes omite algumas escolhas. Partida encerrada mantém a última composição. Erros de rede são estados visuais simulados.

## Desenvolvimento

Com SDK .NET 10 na raiz do projeto

    dotnet restore
    dotnet build -c Release
    dotnet test -c Release
    dotnet run --project src/Orbit.Desktop
    dotnet publish src/Orbit.Desktop -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o win

Os testes do núcleo rodam em Linux. A interface exige Windows. Veja [análise](docs/ARCHITECTURE.md) e [progresso](PROGRESS.md). Referência original [WAIUA](https://github.com/soneliem/waiua), licença em LICENSE-WAIUA.
