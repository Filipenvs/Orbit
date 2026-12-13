using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Orbit.Core;

namespace Orbit.Desktop;

public partial class MainWindow : Window
{
    readonly Session session = new(new Demo());
    readonly string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Orbit", "settings.json");
    readonly CancellationTokenSource lifetime = new();
    int page;
    Player? selected;
    bool updating;
    public MainWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await Load(Preferences.Read(file));
        Closed += (_, _) => lifetime.Cancel();
    }
    async Task Load(Preferences settings)
    {
        updating = true;
        Busy.Visibility = Visibility.Visible;
        Scenes.IsEnabled = LanguageButton.IsEnabled = false;
        try
        {
            await session.Change(settings, lifetime.Token);
            selected = session.Players.FirstOrDefault(p => p.Name == selected?.Name);
            Scenes.ItemsSource = session.States;
            Scenes.SelectedIndex = (int)settings.Scene;
            LanguageButton.Content = settings.English ? "PT   Português" : "EN   English";
            ShowPage(page);
            settings.Save(file);
        }
        catch (OperationCanceledException) when (lifetime.IsCancellationRequested) { }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Hint.Text = session.T("Erro ao salvar preferências", "Could not save preferences");
        }
        finally
        {
            updating = false;
            Busy.Visibility = Visibility.Hidden;
            Scenes.IsEnabled = LanguageButton.IsEnabled = true;
        }
    }
    void ShowPage(int index)
    {
        page = index;
        Nav.Children.Clear();
        foreach (var (i, label) in session.Pages.Index())
        {
            var button = new Button { Content = $"{i + 1:00}    {label}" };
            if (i == page) button.Background = new SolidColorBrush(Color.FromRgb(37, 76, 80));
            button.Click += (_, _) => ShowPage(i);
            Nav.Children.Add(button);
        }
        Heading.Text = session.Pages[page];
        Hint.Text = page == 1 ? session.T("A / B   Equipes     •     Clique em um jogador para abrir o perfil", "A / B   Teams     •     Click a player to open profile") : session.T("Simulação local   /   Dados fictícios", "Local simulation   /   Fictional data");
        Cards.ItemsSource = session.Rows(page, selected).ToList();
    }
    void Inspect(object sender, RoutedEventArgs e)
    {
        if (sender is Button { DataContext: Row { Person: Player player } }) { selected = player; ShowPage(3); }
    }
    async void Choose(object sender, SelectionChangedEventArgs e)
    {
        if (!updating && Scenes.SelectedIndex >= 0) await Load(session.Settings with { Scene = (Scene)Scenes.SelectedIndex });
    }
    async void Toggle(object sender, RoutedEventArgs e) => await Load(session.Settings with { English = !session.Settings.English });
}
