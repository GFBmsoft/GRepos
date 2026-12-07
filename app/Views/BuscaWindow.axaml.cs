using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using Avalonia.VisualTree;
using GRepos.ViewModels;

namespace GRepos.Views;

public partial class BuscaWindow : Window
{
    public BuscaWindow()
    {
        InitializeComponent();
    }

    public BuscaWindow(BuscaViewModel vm) : this()
    {
        DataContext = vm;
        vm.Fechar += Close;

        var caixa = this.FindControl<TextBox>("Caixa");
        var lista = this.FindControl<ListBox>("Lista");
        Opened += async (_, _) =>
        {
            caixa?.Focus();
            await vm.CarregarAsync();
        };

        // Enter na caixa busca; na lista, abre o escolhido no GitHub
        AddHandler(KeyDownEvent, (_, e) =>
        {
            if (e.Key == Key.Escape) Close();
            else if (e.Key == Key.Enter && caixa?.IsFocused == true) vm.BuscarCommand.Execute(null);
            else if (e.Key == Key.Enter && lista?.IsKeyboardFocusWithin == true) vm.AbrirNoGitHubCommand.Execute(null);
            else return;
            e.Handled = true;
        }, RoutingStrategies.Tunnel);

        if (lista is not null)
            lista.DoubleTapped += (_, e) =>
            {
                // dois cliques na barra de rolagem não são escolha
                if ((e.Source as Avalonia.Visual)?.FindAncestorOfType<ListBoxItem>(includeSelf: true) is null) return;
                vm.AbrirNoGitHubCommand.Execute(null);
            };
    }

    private void InitializeComponent() => AvaloniaXamlLoader.Load(this);

    private void Fechar(object? sender, RoutedEventArgs e) => Close();
}
