using System.Text.Json;
using System.Collections.Concurrent;
namespace Orbit.Core;

public enum Scene { Offline, Waiting, Selection, Live, Ended, Unranked, Partial, Unavailable, Connection }
public record Game(string Map, string Score, int Delta);
public record Player(string Name, string? Agent, int Level, string? Rank, int? RR, string Team, string? Party, Game[] History);
public interface IMatchProvider { Task<Player[]> Load(Scene scene, CancellationToken token); }
public sealed class Demo : IMatchProvider
{
    readonly ConcurrentDictionary<Scene, Player[]> cache = new();
    public async Task<Player[]> Load(Scene scene, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (cache.TryGetValue(scene, out var data)) return data;
        await Task.Delay(180, token);
        if (scene is Scene.Offline or Scene.Waiting or Scene.Connection or Scene.Unavailable) return [];
        string[] names = ["Aurora", "Mistral", "Kite", "Sombra", "Caju", "Atlas", "Pixel", "Nebula", "Sol", "Nori"];
        string[] agents = ["Jett", "Omen", "Sage", "Sova", "Raze", "Cypher", "Viper", "Reyna", "Fade", "Neon"];
        string[] ranks = ["Diamond II", "Platinum III", "Diamond I", "Ascendant I"];
        return cache.GetOrAdd(scene, names.Select((name, i) =>
        {
            bool hidden = i == 0 && scene is Scene.Unranked or Scene.Partial;
            return new Player(name, (scene == Scene.Partial && i == 0) || (scene == Scene.Selection && i % 3 == 0) ? null : agents[i],
                207 - i * 13, hidden ? null : ranks[i % 4], hidden ? null : (68 + i * 17) % 100, i < 5 ? "A" : "B", i < 2 ? "01" : null,
                scene == Scene.Partial && i == 0 ? [] : [new("Haven", "13 – 8", 21 - i), new("Split", "10 – 13", -14 - i), new("Lotus", "14 – 12", 16 + i)]);
        }).ToArray());
    }
}
public record Preferences(bool English = false, Scene Scene = Scene.Live)
{
    public static Preferences Read(string path)
    {
        try
        {
            var value = JsonSerializer.Deserialize<Preferences>(File.ReadAllText(path));
            if (value != null && Enum.IsDefined(value.Scene)) return value;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException) { }
        return new();
    }
    public void Save(string path)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path, JsonSerializer.Serialize(this));
    }
}
public record Row(string Tag, string Title, string Detail, string Value, string Info, string Color, int Progress = 0, Player? Person = null);
public class Session(IMatchProvider provider)
{
    public Player[] Players { get; private set; } = [];
    public Preferences Settings { get; private set; } = new();
    public string T(string pt, string en) => Settings.English ? en : pt;
    public string[] Pages => T("Resumo|Partida|Histórico|Perfil|Ajustes|Sobre", "Overview|Match|History|Profile|Settings|About").Split('|');
    public string[] States => T("Desconectado|Aguardando partida|Seleção de agentes|Em partida|Partida encerrada|Sem rank|Dados parciais|Serviço indisponível|Falha de conexão", "Offline|Waiting for match|Agent selection|In match|Match ended|Unranked|Partial data|Service unavailable|Connection failed").Split('|');
    public async Task Change(Preferences next, CancellationToken token = default)
    {
        var result = await provider.Load(next.Scene, token);
        token.ThrowIfCancellationRequested();
        Settings = next;
        Players = result;
    }
    const string Mint = "#64E8C2", Coral = "#FF879B";
    public IEnumerable<Row> Rows(int page, Player? selected)
    {
        var p = selected ?? Players.FirstOrDefault();
        if (page == 4)
        {
            yield return new("01", T("Idioma", "Language"), T("Use o botão no rodapé", "Use the footer button"), Settings.English ? "EN" : "PT", "", Mint);
            yield return new("02", T("Cenário", "Scenario"), T("Escolha uma simulação no topo", "Select a simulation above"), States[(int)Settings.Scene], "", Mint);
        }
        else if (page == 5)
        {
            yield return new("◎", "Orbit   /   0.1", T("Inspirado em WAIUA, de Soneliem", "Inspired by WAIUA by Soneliem"), "MIT", "WAIUA", Mint);
            yield return new("◇", T("Modo local", "Local mode"), T("Dados fictícios • Sem vínculo com a Riot Games", "Synthetic data • Unaffiliated with Riot Games"), "DEMO", "", Mint);
        }
        else if (p == null)
        {
            yield return new("—", States[(int)Settings.Scene], T("Escolha outro cenário para ver jogadores", "Choose another scenario to see players"), "", "", Coral);
        }
        else if (page == 1)
        {
            foreach (var a in Players)
                yield return new(a.Team, a.Name + (a.Party != null ? "   ·   #" + a.Party : ""), (a.Agent ?? "—") + "   /   LV " + a.Level, a.Rank ?? "—", a.RR is int n ? n + " RR" : "—", a.Team == "A" ? Mint : Coral, a.RR ?? 0, a);
        }
        else
        {
            if (page != 2) yield return new(p.Team, p.Name, (p.Agent ?? "—") + "   /   LV " + p.Level, p.Rank ?? "—", p.RR is int rr ? rr + " RR" : "—", Mint, p.RR ?? 0, p);
            if (page == 0) yield return new("Σ", T("Saldo recente", "Recent change"), p.History.Length + T(" partidas", " matches"), p.History.Length == 0 ? "—" : p.History.Sum(g => g.Delta).ToString("+0;-0;0") + " RR", "", Mint);
            if (p.History.Length == 0) yield return new("—", T("Sem histórico", "No history"), p.Name, "", "", Coral);
            foreach (var g in p.History) yield return new(g.Delta > 0 ? "↑" : "↓", g.Map, p.Name, g.Score, g.Delta.ToString("+0;-0") + " RR", g.Delta > 0 ? Mint : Coral);
        }
    }
}
