using Orbit.Core;

public class SessionTests
{
    [Theory]
    [InlineData(Scene.Live, 10)]
    [InlineData(Scene.Ended, 10)]
    [InlineData(Scene.Selection, 10)]
    [InlineData(Scene.Unranked, 10)]
    [InlineData(Scene.Partial, 10)]
    [InlineData(Scene.Waiting, 0)]
    [InlineData(Scene.Connection, 0)]
    [InlineData(Scene.Unavailable, 0)]
    [InlineData(Scene.Offline, 0)]
    public async Task Screens(Scene scene, int count)
    {
        var s = new Session(new Demo());
        await s.Change(new(true, scene));
        Assert.Equal(count, s.Players.Length);
        Assert.Equal("Match", s.Pages[1]);
        foreach (var i in Enumerable.Range(0, 6)) Assert.NotEmpty(s.Rows(i, null));
        if (count > 0)
        {
            Assert.Equal(5, s.Rows(1, null).Count(r => r.Tag == "A"));
            Assert.Equal("Nori", s.Rows(3, s.Players.Last()).First().Title);
        }
        if (scene == Scene.Partial) Assert.Empty(s.Players[0].History);
        if (scene == Scene.Unranked) Assert.Null(s.Players[0].Rank);
    }
    [Fact]
    public async Task CancelKeepsState()
    {
        var s = new Session(new Demo());
        await s.Change(new());
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => s.Change(new(true, Scene.Waiting), new(true)));
        Assert.Equal(10, s.Players.Length);
        Assert.Equal("Partida", s.Pages[1]);
    }
    [Fact]
    public void SettingsRoundTrip()
    {
        var file = Path.GetTempFileName();
        try
        {
            Assert.Equal(new Preferences(), Preferences.Read(file));
            var settings = new Preferences(true, Scene.Selection);
            settings.Save(file);
            Assert.Equal(settings, Preferences.Read(file));
        }
        finally { File.Delete(file); }
    }
}
