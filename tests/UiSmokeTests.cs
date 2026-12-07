using System.Linq;
using Avalonia.VisualTree;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Headless.XUnit;
using GRepos.Models;
using GRepos.ViewModels;
using GRepos.Views;
using Xunit;

[assembly: AvaloniaTestApplication(typeof(GRepos.Tests.TestAppBuilder))]

namespace GRepos.Tests;

public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder
        .Configure<App>()
        .UseSkia()
        .WithInterFont()
        .UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false });
}

/// <summary>
/// Carrega cada tela de verdade: erro de XAML ou de binding só aparece quando o
/// template é construído, e é exatamente o que quebra em produção.
/// </summary>
public class UiSmokeTests
{
    private static Repo DemoRepo() => new()
    {
        Id = "r1",
        Name = "Financeiro",
        Path = System.IO.Directory.GetCurrentDirectory(),
        PairKey = "Financeiro",
        Role = "origem",
    };

    private sealed class FakeDialogs : IDialogService
    {
        public Task<bool> ConfirmAsync(string title, string message) => Task.FromResult(false);
        public Task<string?> PickFolderAsync(string title) => Task.FromResult<string?>(null);
        public Task<string?> PromptAsync(string title, string label, string initial = "") => Task.FromResult<string?>(null);
        public Task<(string Nome, string Cor)?> ShowGroupAsync(string t, string n, string c) => Task.FromResult<(string, string)?>(null);
        public Task ShowAddRepoAsync(MainViewModel main) => Task.CompletedTask;
        public Task ShowRepoConfigAsync(MainViewModel main, Repo repo) => Task.CompletedTask;
        public Task ShowSettingsAsync(MainViewModel main) => Task.CompletedTask;
        public Task ShowBranchesAsync(MainViewModel main, Repo repo) => Task.CompletedTask;
        public Task ShowEsteiraAsync(string s, string b, string u, string n, int v) => Task.CompletedTask;
        public Task ShowNovidadesAsync() => Task.CompletedTask;
        public Task ShowStashAsync(MainViewModel main, Repo repo) => Task.CompletedTask;
    }

    [AvaloniaFact]
    public void Preferencias_monta_com_o_campo_do_git_bash()
    {
        var main = new MainViewModel(new FakeDialogs());
        var janela = new SettingsWindow(main) { SecaoAberta = "Terminal" };
        janela.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        // o campo mostra o que o botão Terminal vai abrir, ou o aviso de que não achou
        var textos = janela.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text ?? "").ToList();
        Assert.Contains(textos, t => t.StartsWith("Abre: ") || t.Contains("Git Bash não encontrado"));
        janela.Close();
    }

    /// <summary>Uma seção por vez: escolher na lista troca o painel, e as outras ficam escondidas.</summary>
    [AvaloniaFact]
    public void Preferencias_mostra_so_a_secao_escolhida()
    {
        var janela = new SettingsWindow(new MainViewModel(new FakeDialogs()));
        janela.Show();

        var lista = janela.GetVisualDescendants().OfType<ListBox>().First();
        var secoes = lista.Items.Cast<string>().ToList();
        Assert.Equal(new[] { "Aparência", "Geral", "Obter e puxar", "Terminal", "Diff externo", "Contas", "Sobre", "Notas da versão" }, secoes);
        Assert.Equal(SettingsWindow.Secoes, secoes);

        bool Visivel(string rotulo) => janela.GetVisualDescendants().OfType<TextBlock>()
            .Any(t => t.Text == rotulo && t.IsEffectivelyVisible);

        Assert.True(Visivel("Tema"));
        Assert.False(Visivel("Token de acesso pessoal"));

        lista.SelectedIndex = secoes.IndexOf("Contas");
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.True(Visivel("Token de acesso pessoal"));
        Assert.True(Visivel("Gerenciador de credenciais"));
        Assert.False(Visivel("Tema"));
        janela.Close();
    }

    /// <summary>
    /// Configurações no padrão das do GNotas (EV19): cada seção da lista com o glifo dela, e as
    /// escolhas curtas (tema, densidade, árvore, aba) em botões lado a lado, não em caixa de seleção.
    /// </summary>
    [AvaloniaFact]
    public void Configuracoes_tem_glifo_nas_secoes_e_opcoes_lado_a_lado()
    {
        var janela = new SettingsWindow(new MainViewModel(new FakeDialogs()));
        janela.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var lista = janela.GetVisualDescendants().OfType<ListBox>().First();
        var glifos = lista.GetVisualDescendants().OfType<TextBlock>().Where(t => t.Classes.Contains("glifo")).ToList();
        Assert.Equal(SettingsWindow.Secoes.Length, glifos.Count);
        Assert.All(glifos, g => Assert.False(string.IsNullOrEmpty(g.Text)));

        Assert.Empty(janela.GetVisualDescendants().OfType<ComboBox>());
        var tema = janela.GetVisualDescendants().OfType<Border>().First(b => b.Classes.Contains("modos"));
        var botoes = tema.GetVisualDescendants().OfType<Button>().ToList();
        Assert.Equal(new[] { "Escuro", "Claro" }, botoes.Select(b => b.Content as string));
        Assert.Single(botoes, b => b.Classes.Contains("ativo"));

        // escolher acende a escolhida e apaga a outra
        var apagada = botoes.First(b => !b.Classes.Contains("ativo"));
        apagada.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        Assert.True(apagada.Classes.Contains("ativo"));
        Assert.Single(botoes, b => b.Classes.Contains("ativo"));
        janela.Close();
    }

    /// <summary>
    /// O Sobre das Configurações, como o do GTerm: a versão e um botão só, que procura e, achando
    /// versão nova, vira o de atualizar (verde). Nada aqui vai à rede: a release é de mentira.
    /// </summary>
    [AvaloniaFact]
    public async Task Sobre_procura_e_o_mesmo_botao_vira_o_de_atualizar()
    {
        var main = new MainViewModel(new FakeDialogs())
        {
            VersaoDoApp = "1.0.0.10",
            ProcurarRelease = () => Task.FromResult<GRepos.Services.Release?>(new GRepos.Services.Release { Tag = "1.0.0.11" }),
        };
        var janela = new SettingsWindow(main) { SecaoAberta = "Sobre" };
        janela.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        Button Botao() => janela.GetVisualDescendants().OfType<Button>()
            .First(b => b.Classes.Contains("pilula") && (b.Classes.Contains("azul") || b.Classes.Contains("verde"))
                        && b.GetVisualDescendants().OfType<TextBlock>().Any(t => (t.Text ?? "").Contains("tualiza")));
        string Rotulo() => string.Join(" ", Botao().GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text));

        Assert.Contains(janela.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "GRepos 1.0.0.10");
        Assert.Contains("Procurar atualização", Rotulo());
        Assert.True(Botao().Classes.Contains("azul"));

        Botao().RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(Button.ClickEvent));
        await Espera.Ate(() => main.TemAtualizacao);
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        Assert.Contains("Atualizar para 1.0.0.11", Rotulo());
        Assert.True(Botao().Classes.Contains("verde"));
        Assert.Equal("Versão nova: 1.0.0.11.", main.SituacaoDaVersao);
        Assert.Contains(janela.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Versão nova: 1.0.0.11.");
        janela.Close();
    }

    private static void Render(Control view, object dataContext)
    {
        var window = new Window { Width = 1200, Height = 800, Content = view };
        view.DataContext = dataContext;
        window.Show();
        window.Measure(new Size(1200, 800));
        window.Arrange(new Rect(0, 0, 1200, 800));
        window.Close();
    }

    /// <summary>Os dois modos da tela de adicionar, com grupos na lista: o nome segue o link.</summary>
    [AvaloniaFact]
    public void Adicionar_repositorio_monta_nos_dois_modos()
    {
        var main = new MainViewModel(new FakeDialogs());
        main.CreateGroup("Financeiro");
        var janela = new AddRepoWindow(main, new FakeDialogs(), clonar: true);
        janela.Show();

        var link = janela.GetVisualDescendants().OfType<TextBox>()
            .First(t => t.Watermark?.ToString()?.StartsWith("https://") == true);
        link.Text = "https://github.com/bmsoftsistemas-mysql/bmOS.git";
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.Contains(janela.GetVisualDescendants().OfType<TextBox>(), t => t.Text == "bmOS");
        Assert.Contains(janela.GetVisualDescendants().OfType<Button>(), b => TextoDo(b) == "Clonar");

        janela.GetVisualDescendants().OfType<RadioButton>().First().IsChecked = true;
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.Contains(janela.GetVisualDescendants().OfType<Button>(), b => TextoDo(b) == "Adicionar");
        janela.Close();
    }

    [AvaloniaFact]
    public void ChangesView_monta_com_arquivos_e_diff()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new ChangesViewModel(DemoRepo(), main, split: true);

        // as listas precisam ter itens: erro dentro do ItemTemplate só aparece
        // quando o template é realmente construído
        vm.Staged.Add(new FileItemViewModel
        {
            Change = new FileChange { Path = "src/Unit1.pas", Index = "M", Worktree = ".", Kind = ChangeKind.Tracked },
            Staged = true,
        });
        vm.Unstaged.Add(new FileItemViewModel
        {
            Change = new FileChange { Path = "novo.txt", Index = ".", Worktree = "?", Kind = ChangeKind.Untracked },
            Staged = false,
        });

        vm.Diff.Load("""
        diff --git a/a.txt b/a.txt
        --- a/a.txt
        +++ b/a.txt
        @@ -1,2 +1,2 @@
         um
        -dois
        +DOIS
        """, "Preparar bloco", _ => Task.CompletedTask);

        Render(new ChangesView(), vm);
    }

    [AvaloniaFact]
    public void ChangesView_monta_no_modo_unificado()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new ChangesViewModel(DemoRepo(), main, split: false);
        vm.Diff.Load("@@ -1 +1 @@\n-a\n+b\n");

        Render(new ChangesView(), vm);
    }

    [AvaloniaFact]
    public void HistoryView_monta_com_grafo_e_detalhe()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new HistoryViewModel(DemoRepo(), main, 50, split: true);
        vm.Commits.Add(new CommitRowViewModel
        {
            Commit = new Commit { Hash = "abc1234567", Subject = "Commit de teste", Author = "Teste", Date = "2026-01-01T10:00:00Z", Refs = { "HEAD -> main", "origin/main" } },
            Row = new GRepos.Services.GraphRow(),
            MaxLanes = 2,
        });
        vm.Files.Add(new CommitFileViewModel { File = new CommitFile { Path = "a.txt", Added = 3, Removed = 1, Status = "M" } });
        vm.HasDetail = true;

        Render(new HistoryView(), vm);
    }

    /// <summary>
    /// No Markdown renderizado cada parágrafo é um texto à parte, e a seleção parava na
    /// borda de cada um: não dava para marcar e copiar a mensagem inteira. Agora o arraste
    /// atravessa os blocos, e "selecionar tudo" pega o documento todo.
    /// </summary>
    [AvaloniaFact]
    public void Selecao_no_markdown_renderizado_atravessa_os_blocos()
    {
        var view = new MarkdownView { Markdown = "# TESTE\n\nPrimeiro parágrafo.\n\nSegundo parágrafo, o último." };
        var window = new Window { Width = 600, Height = 400, Content = view };
        window.Show();
        window.Measure(new Size(600, 400));
        window.Arrange(new Rect(0, 0, 600, 400));
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var blocos = view.GetVisualDescendants().OfType<SelectableTextBlock>().ToList();
        Assert.Equal(3, blocos.Count);

        Point Em(SelectableTextBlock b, double x, double y) => b.TranslatePoint(new Point(x, y), window)!.Value;

        // aperta no começo do título e arrasta até o meio do último parágrafo
        window.MouseDown(Em(blocos[0], 1, 6), MouseButton.Left);
        window.MouseMove(Em(blocos[1], 40, 6), RawInputModifiers.LeftMouseButton);
        window.MouseMove(Em(blocos[2], 60, 6), RawInputModifiers.LeftMouseButton);
        window.MouseUp(Em(blocos[2], 60, 6), MouseButton.Left);

        Assert.Equal("TESTE", blocos[0].SelectedText);
        Assert.Equal("Primeiro parágrafo.", blocos[1].SelectedText); // o do meio entra inteiro
        Assert.StartsWith("Segundo", blocos[2].SelectedText);        // o da ponta, até o ponteiro
        Assert.NotEqual("Segundo parágrafo, o último.", blocos[2].SelectedText);
        Assert.False(view.TudoSelecionado);
        Assert.StartsWith("TESTE" + System.Environment.NewLine + "Primeiro parágrafo." + System.Environment.NewLine + "Segundo",
            view.TextoSelecionado());

        // um clique novo começa do zero: a seleção dos outros blocos sai
        window.MouseDown(Em(blocos[1], 1, 6), MouseButton.Left);
        window.MouseUp(Em(blocos[1], 1, 6), MouseButton.Left);
        Assert.Equal("", blocos[0].SelectedText);
        Assert.Equal("", blocos[2].SelectedText);

        // Ctrl+A marca o documento inteiro
        blocos[1].Focus();
        window.KeyPressQwerty(PhysicalKey.A, RawInputModifiers.Control);
        Assert.True(view.TudoSelecionado);
        Assert.Equal(
            string.Join(System.Environment.NewLine, "TESTE", "Primeiro parágrafo.", "Segundo parágrafo, o último."),
            view.TextoSelecionado());

        window.Close();
    }

    /// <summary>A mensagem do commit nos dois modos: como foi escrita e renderizada como Markdown.</summary>
    [AvaloniaFact]
    public void HistoryView_monta_a_mensagem_como_texto_e_como_markdown()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new HistoryViewModel(DemoRepo(), main, 50, split: true)
        {
            DetailSubject = "Dav 1.44.0.0 [auto] [cooldown=0]",
            DetailBody = "# TESTE\n\n- [Pedido 6443](http://bmsoft.ddns.net:8088/mantis/view.php?id=6443):\n  - Voltando modulo para versão em produção após teste",
            HasDetail = true,
        };

        var view = new HistoryView { DataContext = vm };
        var window = new Window { Width = 1200, Height = 800, Content = view };
        window.Show();
        foreach (var markdown in new[] { false, true })
        {
            vm.CorpoEmMarkdown = markdown;
            Avalonia.Threading.Dispatcher.UIThread.RunJobs(); // o painel que ficou visível só é montado no ciclo de layout
            window.Measure(new Size(1200, 800));
            window.Arrange(new Rect(0, 0, 1200, 800));
        }

        // renderizado, o link vira texto clicável: o endereço cru não aparece mais na tela
        var renderizado = view.GetVisualDescendants().OfType<MarkdownView>().Single(m => m.Markdown.Contains("Pedido 6443"));
        Assert.Contains("# TESTE", renderizado.Markdown);
        Assert.True(vm.CorpoComoMarkdown);
        window.Close();
    }

    /// <summary>Menu de contexto e flyouts só constroem os bindings quando abrem.</summary>
    [AvaloniaFact]
    public void HistoryView_abre_o_menu_de_acoes_do_commit()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new HistoryViewModel(DemoRepo(), main, 50, split: true);
        vm.Commits.Add(new CommitRowViewModel
        {
            Commit = new Commit { Hash = "abc1234567", Subject = "Commit de teste", Date = "2026-01-01T10:00:00Z" },
            Row = new GRepos.Services.GraphRow(),
            MaxLanes = 1,
        });
        vm.HasDetail = true;

        var view = new HistoryView { DataContext = vm };
        var window = new Window { Width = 1200, Height = 800, Content = view };
        window.Show();

        var lista = view.GetVisualDescendants().OfType<ListBox>().First();
        lista.ContextMenu!.Open(lista);
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        var itens = lista.ContextMenu.Items.OfType<MenuItem>().Select(m => m.Header as string).ToList();
        Assert.Contains("Cherry-pick na branch atual", itens);
        lista.ContextMenu.Close();

        var resetar = view.GetVisualDescendants().OfType<Button>().First(b => TextoDo(b) == "Resetar para cá ▾");
        resetar.Flyout!.ShowAt(resetar);
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        resetar.Flyout.Hide();
        window.Close();
    }

    /// <summary>Sem mensagem não há commit: o botão fica desligado, e mensagem só de espaços não conta.</summary>
    [AvaloniaFact]
    public void Commit_fica_desligado_sem_mensagem()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new ChangesViewModel(DemoRepo(), main, split: true);
        vm.Staged.Add(new FileItemViewModel
        {
            Change = new FileChange { Path = "a.pas", Index = "M", Worktree = ".", Kind = ChangeKind.Tracked },
        });

        var view = new ChangesView { DataContext = vm };
        var window = new Window { Width = 1200, Height = 800, Content = view };
        window.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        var commit = view.GetVisualDescendants().OfType<Button>().First(b => TextoDo(b)?.StartsWith("Commit") == true);

        // desligado também na cor: o botão continuava verde, só mais apagado, e parecia ligado
        Avalonia.Media.Color Cor(string recurso) =>
            commit.TryFindResource(recurso, commit.ActualThemeVariant, out var pincel)
                ? ((Avalonia.Media.ISolidColorBrush)pincel!).Color
                : throw new System.InvalidOperationException($"sem o recurso {recurso}");
        Avalonia.Media.Color? Texto() =>
            ((commit.Content as StackPanel)?.Children.OfType<TextBlock>().Last().Foreground as Avalonia.Media.ISolidColorBrush)?.Color;

        Assert.False(commit.IsEffectivelyEnabled);
        Assert.Equal(Cor("TextFaint"), Texto());
        vm.CommitMessage = "   ";
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.False(commit.IsEffectivelyEnabled);
        vm.CommitMessage = "fix: ajuste";
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.True(commit.IsEffectivelyEnabled);
        Assert.Equal(Cor("Green"), Texto());

        if (System.Environment.GetEnvironmentVariable("GREPOS_SHOTS") is { } pasta)
        {
            System.IO.Directory.CreateDirectory(pasta);
            vm.CommitMessage = "";
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            using var foto = window.CaptureRenderedFrame();
            foto?.Save(System.IO.Path.Combine(pasta, "commit-sem-mensagem.png"));
        }
        window.Close();
    }

    /// <summary>
    /// Preparar, Descartar e Remover tudo só ligam com algo a fazer. Com a lista vazia (ou só
    /// conflito, que não se prepara nem se descarta daqui) ficavam acesos e não faziam nada.
    /// </summary>
    [AvaloniaFact]
    public void Botoes_de_tudo_desligam_sem_arquivo()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new ChangesViewModel(DemoRepo(), main, split: true);
        var view = new ChangesView { DataContext = vm };
        var window = new Window { Width = 1200, Height = 800, Content = view };
        window.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        bool Ligado(string inicio)
        {
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            return view.GetVisualDescendants().OfType<Button>()
                .First(b => TextoDo(b)?.StartsWith(inicio) == true).IsEffectivelyEnabled;
        }

        Assert.False(Ligado("Preparar tudo"));
        Assert.False(Ligado("Descartar tudo"));
        Assert.False(Ligado("Remover tudo"));

        var conflito = new FileItemViewModel
        {
            Change = new FileChange { Path = "c.pas", Index = "U", Worktree = "U", Kind = ChangeKind.Conflict },
        };
        vm.Unstaged.Add(conflito);
        Assert.False(Ligado("Preparar tudo"));
        Assert.False(Ligado("Descartar tudo"));

        vm.Unstaged.Add(new FileItemViewModel
        {
            Change = new FileChange { Path = "a.pas", Index = ".", Worktree = "M", Kind = ChangeKind.Tracked },
        });
        Assert.True(Ligado("Preparar tudo"));
        Assert.True(Ligado("Descartar tudo"));

        vm.Staged.Add(new FileItemViewModel
        {
            Change = new FileChange { Path = "b.pas", Index = "M", Worktree = ".", Kind = ChangeKind.Tracked },
            Staged = true,
        });
        Assert.True(Ligado("Remover tudo"));

        vm.Staged.Clear();
        Assert.False(Ligado("Remover tudo"));
        window.Close();
    }

    [AvaloniaFact]
    public void ChangesView_com_varios_marcados_troca_os_rotulos()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new ChangesViewModel(DemoRepo(), main, split: true);
        foreach (var nome in new[] { "a.pas", "b.pas", "c.pas" })
            vm.Unstaged.Add(new FileItemViewModel
            {
                Change = new FileChange { Path = nome, Index = ".", Worktree = "M", Kind = ChangeKind.Tracked },
            });

        var view = new ChangesView { DataContext = vm };
        var window = new Window { Width = 1200, Height = 800, Content = view };
        window.Show();

        var lista = view.FindControl<ListBox>("ListaUnstaged")!;
        lista.SelectedItems!.Add(vm.Unstaged[0]);
        lista.SelectedItems.Add(vm.Unstaged[2]);
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        Assert.Equal("Preparar selecionados (2)", vm.PrepararRotulo);
        Assert.Equal("Descartar selecionados (2)", vm.DescartarRotulo);
        Assert.Contains(view.GetVisualDescendants().OfType<Button>(), b => TextoDo(b) == "Preparar selecionados (2)");

        var reverter = view.FindControl<Button>("Reverter")!;
        reverter.Flyout!.ShowAt(reverter);
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        reverter.Flyout.Hide();
        window.Close();
    }

    /// <summary>
    /// A linha entre "Preparado" e "Alterações locais" se arrasta: puxada para baixo, a
    /// lista de cima cresce e a de baixo encolhe; puxada demais, para no mínimo da de baixo.
    /// </summary>
    [AvaloniaFact]
    public void ChangesView_divisor_entre_as_listas_redimensiona()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new ChangesViewModel(DemoRepo(), main, split: true);
        var view = new ChangesView { DataContext = vm };
        var window = new Window { Width = 1200, Height = 800, Content = view };
        window.Show();
        window.UpdateLayout();

        var preparados = view.FindControl<ListBox>("ListaStaged")!;
        var locais = view.FindControl<ListBox>("ListaUnstaged")!;
        var (alturaDeCima, alturaDeBaixo) = (preparados.Bounds.Height, locais.Bounds.Height);

        var divisor = view.GetVisualDescendants().OfType<GridSplitter>()
            .Single(d => d.ResizeDirection == GridResizeDirection.Rows);
        var alca = divisor.TranslatePoint(new Point(divisor.Bounds.Width / 2, divisor.Bounds.Height / 2), window)!.Value;
        window.MouseDown(alca, MouseButton.Left);
        window.MouseMove(alca + new Point(0, 120));
        window.MouseUp(alca + new Point(0, 120), MouseButton.Left);
        window.UpdateLayout();

        Assert.Equal(alturaDeCima + 120, preparados.Bounds.Height, 1);
        Assert.Equal(alturaDeBaixo - 120, locais.Bounds.Height, 1);

        // até o fim da tela: a lista de baixo fica no mínimo, com o cabeçalho inteiro
        alca = divisor.TranslatePoint(new Point(divisor.Bounds.Width / 2, divisor.Bounds.Height / 2), window)!.Value;
        window.MouseDown(alca, MouseButton.Left);
        window.MouseMove(alca + new Point(0, 2000));
        window.MouseUp(alca + new Point(0, 2000), MouseButton.Left);
        window.UpdateLayout();

        var linhas = ((Grid)divisor.Parent!).RowDefinitions;
        Assert.Equal(linhas[2].MinHeight, linhas[2].ActualHeight, 1);
        window.Close();
    }

    /// <summary>Arquivo em conflito com os botões Meu/Deles e a faixa do merge em andamento.</summary>
    [AvaloniaFact]
    public void ChangesView_monta_com_conflito_e_operacao_em_andamento()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new ChangesViewModel(DemoRepo(), main, split: true)
        {
            Operacao = GRepos.Services.GitService.Operacao.Merge,
        };
        vm.Unstaged.Add(new FileItemViewModel
        {
            Change = new FileChange { Path = "a.pas", Index = "U", Worktree = "U", Kind = ChangeKind.Conflict, Conflito = "UU" },
        });

        var view = new ChangesView { DataContext = vm };
        var window = new Window { Width = 1200, Height = 800, Content = view };
        window.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var botoes = view.GetVisualDescendants().OfType<Button>().Where(b => b.IsEffectivelyVisible)
            .Select(TextoDo).ToList();
        Assert.Contains("Meu", botoes);
        Assert.Contains("Deles", botoes);
        Assert.Contains("Concluir merge", botoes);
        Assert.DoesNotContain("+", botoes); // conflito não se prepara pelo "+"

        var lista = view.FindControl<ListBox>("ListaUnstaged")!;
        lista.ContextMenu!.Open(lista);
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        lista.ContextMenu.Close();
        window.Close();
    }

    [AvaloniaFact]
    public void DiffView_marca_linhas_escolhidas_nos_dois_modos()
    {
        foreach (var split in new[] { true, false })
        {
            var vm = new DiffViewModel { Split = split };
            vm.Load("diff --git a/a b/a\n--- a/a\n+++ b/a\n@@ -1,2 +1,2 @@\n um\n-dois\n+DOIS\n",
                "Preparar bloco", _ => Task.CompletedTask);

            var view = new DiffView { DataContext = vm };
            var window = new Window { Width = 1000, Height = 600, Content = view };
            window.Show();

            DiffRowBase linha = split
                ? vm.Rows.OfType<DiffSplitRow>().First(r => r.RightIsAdd)
                : vm.Rows.OfType<DiffTextRow>().First(r => r.IsAdd);
            vm.AlternarLinha(linha, direita: true);
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();

            Assert.Contains(view.GetVisualDescendants().OfType<Button>(),
                b => TextoDo(b) == "Preparar 1 linha(s)" && b.IsEffectivelyVisible);
            Assert.Contains(view.GetVisualDescendants().OfType<Border>(), b => b.Classes.Contains("sel"));
            window.Close();
        }
    }

    [AvaloniaFact]
    public void Historico_do_arquivo_monta_as_duas_abas()
    {
        var vm = new FileHistoryViewModel(DemoRepo(), "src/Unit1.pas", blame: false, split: true);
        vm.Commits.Add(new FileCommitViewModel
        {
            Commit = new Commit { Hash = "abc1234567", Subject = "Ajusta juros", Author = "Ana", Date = "2026-01-01T10:00:00Z" },
            Caminho = "Unit1.pas", CaminhoAtual = "src/Unit1.pas",
        });
        vm.Blame.Add(new BlameLineViewModel
        {
            Linha = new BlameLine { Hash = new string('a', 40), Linha = 1, Autor = "Ana", Quando = 1767261600, Assunto = "x", Texto = "unit Unit1;" },
            InicioDeBloco = true, Par = true,
        });
        vm.Blame.Add(new BlameLineViewModel
        {
            Linha = new BlameLine { Hash = new string('0', 40), Linha = 2, Texto = "\tinterface" },
            InicioDeBloco = true,
        });

        var janela = new FileHistoryWindow { DataContext = vm };
        janela.Show();
        vm.AbaSelecionada = 1;
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.Contains(janela.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Não commitado");
        janela.Close();
    }

    [AvaloniaFact]
    public void Rebase_interativo_monta_com_itens()
    {
        var vm = new RebaseViewModel(DemoRepo(), "abc");
        foreach (var (h, s) in new[] { ("c", "terceiro"), ("b", "segundo"), ("a", "primeiro") })
            vm.Itens.Add(new RebaseItemViewModel(
                new GRepos.Services.ItemRebase { Hash = new string(h[0], 40), Assunto = s, Mensagem = s }, vm));
        vm.Itens[0].Acao = 1; // renomear mostra a caixa de texto
        vm.Itens[1].Acao = 4; // apagado

        var janela = new RebaseWindow { DataContext = vm };
        janela.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.Contains(janela.GetVisualDescendants().OfType<TextBox>(), t => t.Text == "terceiro");
        Assert.True(vm.PodeAplicar);
        janela.Close();
    }

    /// <summary>Item marcável do clique direito de Obter: um clique alterna a opção uma vez só.</summary>
    [AvaloniaFact]
    public void Opcao_de_tags_no_menu_alterna_com_um_clique()
    {
        var main = new MainViewModel(new FakeDialogs());
        var antes = main.BuscarTodasAsTags;
        // mesma montagem do MainWindow.axaml: marca OneWay, comando alterna
        var item = new MenuItem
        {
            ToggleType = MenuItemToggleType.CheckBox,
            DataContext = main,
            Command = main.AlternarTodasAsTagsCommand,
        };
        item.Bind(MenuItem.IsCheckedProperty, new Avalonia.Data.Binding(nameof(MainViewModel.BuscarTodasAsTags))
        {
            Mode = Avalonia.Data.BindingMode.OneWay,
        });
        var janela = new Window { Content = new Menu { Items = { item } } };
        janela.Show();

        item.RaiseEvent(new Avalonia.Interactivity.RoutedEventArgs(MenuItem.ClickEvent));
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.Equal(!antes, main.BuscarTodasAsTags);
        Assert.Equal(!antes, item.IsChecked);
        main.BuscarTodasAsTags = antes;
        janela.Close();
    }

    [AvaloniaFact]
    public void PairView_monta_com_os_dois_lados()
    {
        var main = new MainViewModel(new FakeDialogs());
        var a = DemoRepo();
        var b = new Repo { Id = "r2", Name = "Financeiro MySQL", Path = a.Path, PairKey = "Financeiro", Role = "destino" };
        var vm = new PairViewModel(a, b, main, 50);
        vm.Left.Status = new RepoStatus { Branch = "main", Ahead = 1 };
        vm.Right.Status = new RepoStatus { Branch = "main", Unstaged = 2 };
        vm.Left.OnlyHere.Add(new PairCommitViewModel { Subject = "Só na origem", Short = "abc1234" });

        Render(new PairView(), vm);
    }

    [AvaloniaFact]
    public void ChangesView_monta_com_quebra_de_linha_ligada()
    {
        var main = new MainViewModel(new FakeDialogs());
        var vm = new ChangesViewModel(DemoRepo(), main, split: true);
        vm.Diff.Wrap = true;
        vm.Diff.Load("@@ -1 +1 @@\n-linha curta\n+" + new string('x', 400) + "\n");

        Render(new ChangesView(), vm);
    }

    [AvaloniaFact]
    public void PainelView_monta_com_cartoes_em_situacoes_diferentes()
    {
        var main = new MainViewModel(new FakeDialogs());

        // um de cada situação: é o que constrói todos os ramos do template
        var limpo = new CartaoRepoViewModel(
            new Repo { Id = "r1", Name = "Financeiro" },
            new RepoStatus { Branch = "main" }, "#DB4C9B", main) { CiSituacao = "sucesso" };

        var sujo = new CartaoRepoViewModel(
            new Repo { Id = "r2", Name = "Notas" },
            new RepoStatus { Branch = "fix/x", Ahead = 2, Behind = 1, Unstaged = 3, PendingFiles = 3 },
            "#1F9D55", main) { CiSituacao = "falha" };

        var semCi = new CartaoRepoViewModel(
            new Repo { Id = "r3", Name = "Backup" },
            new RepoStatus { Branch = "main", Conflicted = 2 }, "#5D6675", main) { CiSituacao = "nenhum" };

        // ainda consultando a API: o cartão não pode aparecer como "sem esteira"
        var consultando = new CartaoRepoViewModel(
            new Repo { Id = "r4", Name = "DAV" }, new RepoStatus { Branch = "main" }, "#4F8CFF", main);

        var comErro = new CartaoRepoViewModel(
            new Repo { Id = "r5", Name = "Sumiu" },
            new RepoStatus { Error = "pasta não encontrada" }, "#5D6675", main) { CiSituacao = "nenhum" };

        var vm = new PainelViewModel("Módulos", "5 repositório(s)",
            new[] { limpo, sujo, semCi, consultando, comErro }, main);

        // pasta com subpastas: a lista de dentro reusa o modelo da seção, e só aparece
        // erro de binding nele se as subseções estiverem populadas
        vm.Secoes = new System.Collections.ObjectModel.ObservableCollection<SecaoPainelViewModel>
        {
            new()
            {
                Titulo = "DBISAM", MostraTitulo = true,
                Cartoes = new System.Collections.ObjectModel.ObservableCollection<CartaoRepoViewModel> { limpo },
                Subsecoes = new System.Collections.ObjectModel.ObservableCollection<SecaoPainelViewModel>
                {
                    new()
                    {
                        Titulo = "Componentes", MostraTitulo = true,
                        Cartoes = new System.Collections.ObjectModel.ObservableCollection<CartaoRepoViewModel> { sujo, semCi },
                    },
                    new()
                    {
                        Titulo = "Projetos", MostraTitulo = true, Recolhido = true,
                        Cartoes = new System.Collections.ObjectModel.ObservableCollection<CartaoRepoViewModel> { consultando },
                    },
                },
            },
            new()
            {
                Titulo = "Sem grupo", MostraTitulo = true,
                Cartoes = new System.Collections.ObjectModel.ObservableCollection<CartaoRepoViewModel> { comErro },
            },
        };

        // o cartão de perfil é outro template: precisa ser construído aqui também, com os
        // quadros populados (legenda das linguagens e barras da semana são listas)
        vm.Perfil = PerfilComQuadros(limpo.Repo, sujo.Repo);

        Render(new PainelView(), vm);
    }

    private static PerfilViewModel PerfilComQuadros(params Repo[] repos)
    {
        var contagem = new ContagemDeLinhas
        {
            Adicionadas = 46_835, Removidas = 9_770, Quando = "2026-11-17T12:00:00Z",
            Linguagens = new System.Collections.Generic.Dictionary<string, long>
            {
                ["Pascal"] = 31_000, ["C#"] = 12_400, ["SQL"] = 2_100, ["Go"] = 900, ["PowerShell"] = 300,
                ["Shell"] = 120, ["Lua"] = 60,
            },
        };

        return new PerfilViewModel("GFBmsoft", repos, contagem)
        {
            Perfil = new GRepos.Services.Perfil
            {
                Login = "GFBmsoft", Nome = "Gabriel", Bio = "bio", Empresa = "BMSoft",
                Local = "SC", RepositoriosPublicos = 3, Seguidores = 4, Estrelas = 13,
                Linguagens = new[] { "C#" },
            },
            Dias = DiasDeTeste(),
            TotalContribuicoes = 321,
            Resumo = new GRepos.Services.ResumoDeContribuicoes
            {
                Commits = 238, PullRequests = 2, Revisoes = 1, Issues = 1, Privadas = 911,
            },
        };
    }

    /// <summary>
    /// O clique direito do cartão de perfil troca a cor de destaque dos quadros: a marcada no
    /// menu acompanha a escolha, e as barras do ritmo, o anel e o ano das sequências mudam juntos.
    /// </summary>
    [AvaloniaFact]
    public void Cor_de_destaque_sai_do_clique_direito_do_cartao()
    {
        var main = new MainViewModel(new FakeDialogs());
        var cartao = new CartaoRepoViewModel(
            new Repo { Id = "r1", Name = "Financeiro" }, new RepoStatus { Branch = "main" }, "#DB4C9B", main);
        var vm = new PainelViewModel("Todos os repositórios", "1 repositório(s)", new[] { cartao }, main)
        {
            Perfil = PerfilComQuadros(cartao.Repo),
        };

        var janela = new Window { Width = 1200, Height = 900, Content = new PainelView { DataContext = vm } };
        janela.Show();
        janela.UpdateLayout();

        var comMenu = janela.GetVisualDescendants().OfType<Border>().Single(b =>
            b.ContextMenu?.Items.OfType<MenuItem>().Any(m => Equals(m.Header, "Cor de destaque dos quadros")) == true);
        comMenu.ContextMenu!.Open(comMenu);
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var pai = comMenu.ContextMenu.Items.OfType<MenuItem>().Single(m => Equals(m.Header, "Cor de destaque dos quadros"));
        Assert.Equal("Cor de destaque dos quadros", pai.Header);
        var opcoes = pai.Items.OfType<MenuItem>().ToList();
        Assert.Equal(7, opcoes.Count);
        Assert.Equal(new[] { "github" }, opcoes.Where(o => o.IsChecked).Select(o => o.CommandParameter));

        var roxo = opcoes.Single(o => (string?)o.CommandParameter == "roxo");
        roxo.Command!.Execute(roxo.CommandParameter);
        comMenu.ContextMenu.Close();
        janela.UpdateLayout();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        Assert.Equal(new[] { "roxo" }, opcoes.Where(o => o.IsChecked).Select(o => o.CommandParameter));

        var esperado = ((Avalonia.Media.ISolidColorBrush)ResourceBrushConverter.Resolve("Purple")!).Color;
        Avalonia.Media.Color CorDe(Avalonia.Media.IBrush? b) => ((Avalonia.Media.ISolidColorBrush)b!).Color;

        var barras = janela.GetVisualDescendants().OfType<Border>()
            .Where(b => b.Width == 12 && b.CornerRadius.TopLeft == 3).ToList();
        Assert.Equal(7, barras.Count);
        Assert.All(barras, b => Assert.Equal(esperado, CorDe(b.Background)));
        Assert.Equal(esperado, CorDe(janela.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Arc>().Single().Stroke));
        Assert.Equal(esperado, CorDe(janela.GetVisualDescendants().OfType<GRepos.Controls.BarrasDoAno>().Single().Destaque));
        Assert.Equal(esperado, CorDe(janela.GetVisualDescendants().OfType<GRepos.Controls.GradeContribuicoes>().Single().Destaque));

        janela.Close();
    }

    /// <summary>
    /// "Estilo dos quadros", no mesmo clique direito: no retrô os quatro quadros viram displays de
    /// LEDs na proporção 150 × 73 e os clássicos somem; de volta ao clássico, o contrário.
    /// </summary>
    [AvaloniaFact]
    public void Estilo_retro_troca_os_quadros_pelos_displays()
    {
        var main = new MainViewModel(new FakeDialogs());
        var cartao = new CartaoRepoViewModel(
            new Repo { Id = "r1", Name = "Financeiro" }, new RepoStatus { Branch = "main" }, "#DB4C9B", main);
        var vm = new PainelViewModel("Todos os repositórios", "1 repositório(s)", new[] { cartao }, main)
        {
            Perfil = PerfilComQuadros(cartao.Repo),
        };
        vm.Perfil!.QuadrosAnimados = false;

        var janela = new Window { Width = 1600, Height = 900, Content = new PainelView { DataContext = vm } };
        janela.Show();
        janela.UpdateLayout();

        var comMenu = janela.GetVisualDescendants().OfType<Border>().Single(b =>
            b.ContextMenu?.Items.OfType<MenuItem>().Any(m => Equals(m.Header, "Estilo dos quadros")) == true);
        comMenu.ContextMenu!.Open(comMenu);
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var estilos = comMenu.ContextMenu.Items.OfType<MenuItem>().Single(m => Equals(m.Header, "Estilo dos quadros"))
            .Items.OfType<MenuItem>().ToList();
        Assert.Equal(new object?[] { "classico", "pontos", "flutuante", "oled" }, estilos.Select(e => e.CommandParameter));
        Assert.Equal(new object?[] { "classico" }, estilos.Where(e => e.IsChecked).Select(e => e.CommandParameter));

        var leds = janela.GetVisualDescendants().OfType<GRepos.Controls.PainelDeLeds>().ToList();
        Assert.Equal(4, leds.Count);
        Assert.All(leds, l => Assert.False(l.IsEffectivelyVisible));

        var oled = estilos.Single(e => (string?)e.CommandParameter == "oled");
        oled.Command!.Execute(oled.CommandParameter);
        comMenu.ContextMenu.Close();
        janela.UpdateLayout();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        Assert.Equal(new object?[] { "oled" }, estilos.Where(e => e.IsChecked).Select(e => e.CommandParameter));
        Assert.All(leds, l =>
        {
            Assert.True(l.IsEffectivelyVisible);
            Assert.NotNull(l.Display);
            Assert.Equal("oled", l.Estilo);
            Assert.InRange(l.Bounds.Width, 320, 450);
            // na proporção do display, com a folga do arredondamento do layout em pixel inteiro
            Assert.True(System.Math.Abs(l.Bounds.Width * 73 / 150 - l.Bounds.Height) <= 1,
                $"display com {l.Bounds.Width} × {l.Bounds.Height}");
        });
        Assert.False(janela.GetVisualDescendants().OfType<GRepos.Controls.BarraDeLinguagens>().Single().IsEffectivelyVisible);
        Assert.False(janela.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Arc>().Single().IsEffectivelyVisible);

        // desenha de verdade nos três estilos, sem exceção no Render
        foreach (var estilo in new[] { "oled", "pontos", "flutuante" })
        {
            vm.Perfil.EscolherEstiloCommand.Execute(estilo);
            janela.UpdateLayout();
            Assert.NotNull(janela.CaptureRenderedFrame());
        }

        // e com o relógio andando: as entradas e o anel se redesenham sem erro
        vm.Perfil.QuadrosAnimados = true;
        Assert.All(leds, l => Assert.NotNull(l.Tempo));
        for (var i = 0; i < 8; i++)
        {
            System.Threading.Thread.Sleep(60);
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            Assert.NotNull(janela.CaptureRenderedFrame());
        }

        janela.Close();
        Assert.All(leds, l => Assert.Null(l.Tempo)); // fora da tela, o relógio para
    }

    /// <summary>
    /// A faixa de quadros do cartão de perfil (no desenho do github-cool-readme): os quatro numa
    /// fileira em janela larga, dois a dois na estreita, nunca três e um sozinho embaixo.
    /// </summary>
    [AvaloniaFact]
    public void Quadros_do_perfil_ficam_em_fileiras_fechadas()
    {
        var main = new MainViewModel(new FakeDialogs());
        var cartao = new CartaoRepoViewModel(
            new Repo { Id = "r1", Name = "Financeiro" }, new RepoStatus { Branch = "main" }, "#DB4C9B", main);
        var vm = new PainelViewModel("Todos os repositórios", "1 repositório(s)", new[] { cartao }, main)
        {
            Perfil = PerfilComQuadros(cartao.Repo),
        };

        foreach (var (largura, fileiras) in new[] { (1200, 1), (820, 2) })
        {
            var janela = new Window { Width = largura, Height = 900, Content = new PainelView { DataContext = vm } };
            janela.Show();
            janela.UpdateLayout();
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();

            var grade = janela.GetVisualDescendants().OfType<GRepos.Controls.GradeCartoes>()
                .First(g => g.SemSobra);
            var quadros = grade.Children.Where(c => c.IsVisible).ToList();

            Assert.Equal(4, quadros.Count);
            Assert.Equal(fileiras, quadros.Select(q => q.Bounds.Y).Distinct().Count());
            // nenhum quadro espremido abaixo do que o conteúdo pede, nem encavalado no vizinho
            var coluna = GRepos.Controls.GradeCartoes.DividirSemSobra(
                grade.Bounds.Width, grade.LarguraMinima, grade.Espaco, quadros.Count).Largura;
            foreach (var fileira in quadros.GroupBy(q => q.Bounds.Y))
            {
                var emOrdem = fileira.OrderBy(q => q.Bounds.X).ToList();
                for (var i = 1; i < emOrdem.Count; i++)
                    Assert.True(emOrdem[i - 1].Bounds.Right <= emOrdem[i].Bounds.X, $"quadros encavalados a {largura} px");
            }
            foreach (var q in quadros)
            {
                q.Measure(Size.Infinity); // a largura que o conteúdo pede, sem aperto
                Assert.True(q.DesiredSize.Width <= coluna + 0.5,
                    $"quadro pede {q.DesiredSize.Width} px e a coluna tem {coluna} px a {largura} px");
            }

            // as listas foram de fato construídas
            var textos = janela.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text).ToList();
            Assert.Contains("Pascal", textos);
            Assert.Contains("Outras", textos);
            Assert.Contains("sáb", textos);
            Assert.Contains("911", textos);
            Assert.True(janela.GetVisualDescendants().OfType<GRepos.Controls.BarraDeLinguagens>().Single().Bounds.Width > 100);
            Assert.True(janela.GetVisualDescendants().OfType<GRepos.Controls.BarrasDoAno>().Single().Bounds.Width > 100);

            janela.Close();
        }
    }

    private static System.Collections.Generic.List<GRepos.Services.DiaContribuicao> DiasDeTeste()
    {
        var hoje = new System.DateTime(2026, 10, 1);
        return Enumerable.Range(0, 365)
            .Select(i => new GRepos.Services.DiaContribuicao(hoje.AddDays(-364 + i), i % 7, i % 5))
            .ToList();
    }

    /// <summary>
    /// O quadriculado mostra só as semanas que cabem, sempre até hoje: em janela estreita
    /// encolhe pela esquerda e, sem espaço para um mínimo, some em vez de espremer o texto.
    /// </summary>
    [AvaloniaFact]
    public void Quadriculado_mostra_as_semanas_que_cabem()
    {
        var grade = new GRepos.Controls.GradeContribuicoes { Dias = DiasDeTeste(), ReservaEsquerda = 300 };

        grade.Measure(new Size(double.PositiveInfinity, 200));
        var cheio = grade.DesiredSize.Width;
        Assert.True(cheio > 500, $"ano inteiro deveria passar de 500px, deu {cheio}");

        grade.Measure(new Size(600, 200));
        Assert.True(grade.DesiredSize.Width <= 300, $"sobrou só 300px, mas pediu {grade.DesiredSize.Width}");
        Assert.True(grade.DesiredSize.Width > 0);

        grade.Measure(new Size(350, 200));
        Assert.Equal(0, grade.DesiredSize.Width);

        // a última coluna é a semana de hoje: o dia sob o ponteiro na ponta direita
        grade.Measure(new Size(600, 200));
        grade.Arrange(new Rect(grade.DesiredSize));
        var dia = grade.DiaEm(new Point(grade.DesiredSize.Width - 3, 13 + 3 * 11 + 2));
        Assert.NotNull(dia);
        Assert.Equal(new System.DateTime(2026, 9, 30), dia!.Data); // quarta-feira
        Assert.Equal("6 contribuições em 30/09/2026", GRepos.Controls.GradeContribuicoes.Dica(dia));
    }

    /// <summary>
    /// Cartão aberto: execução, jobs e etapas são templates aninhados dentro do cartão,
    /// com o DataContext trocado para a esteira — só aparecem com as listas preenchidas.
    /// </summary>
    [AvaloniaFact]
    public void PainelView_monta_com_cartao_aberto_e_passo_a_passo()
    {
        var main = new MainViewModel(new FakeDialogs());

        var aberto = new CartaoRepoViewModel(
            new Repo { Id = "r1", Name = "Financeiro" },
            new RepoStatus { Branch = "develop" }, "#DB4C9B", main) { CiSituacao = "rodando" };

        var esteira = new EsteiraViewModel("", "develop", "", "Financeiro", visiveis: 1, somenteBranch: true);
        var execucao = new CiExecucaoViewModel
        {
            Execucao = new GRepos.Services.CiExecucao
            {
                Id = 1, Numero = 42, Situacao = "rodando", Workflow = "build",
                Titulo = "Pílula de branch na árvore", Branch = "develop", Autor = "GFBmsoft",
            },
        };
        esteira.Execucoes.Add(execucao);
        esteira.Selecionada = execucao;

        var job = new GRepos.Services.CiJob
        {
            Nome = "build", Situacao = "rodando", Duracao = System.TimeSpan.FromSeconds(75),
            Etapas =
            {
                new GRepos.Services.CiEtapa { Numero = 1, Nome = "Checkout", Situacao = "sucesso", Duracao = System.TimeSpan.FromSeconds(3) },
                new GRepos.Services.CiEtapa { Numero = 2, Nome = "Testes", Situacao = "rodando" },
            },
        };
        var jobVm = new CiJobViewModel { Job = job };
        jobVm.SincronizarEtapas(job);
        esteira.Jobs.Add(jobVm);

        aberto.Esteira = esteira;
        aberto.Expandido = true;

        // aberto sem esteira, para o ramo "sem GitHub Actions"
        var semCi = new CartaoRepoViewModel(
            new Repo { Id = "r2", Name = "Backup" }, new RepoStatus { Branch = "main" }, "#5D6675", main)
        { CiSituacao = "nenhum" };
        semCi.Expandido = true;

        var vm = new PainelViewModel("Módulos", "", new[] { aberto, semCi }, main);

        // "esperando por você" com as três colunas: uma com mais do que cabe, uma vazia
        var esperando = new PendenciasViewModel("GFBmsoft");
        GRepos.Services.Pendencia P(int n) => new() { Numero = n, Titulo = "Item " + n, Repo = "GFBmsoft/GRepos", EhPr = true };
        esperando.Aplicar(System.Linq.Enumerable.Range(1, 8).Select(P), new[] { P(20) }, System.Array.Empty<GRepos.Services.Pendencia>());
        vm.Esperando = esperando;
        Assert.True(esperando.Colunas[0].TemResto);

        Assert.True(esteira.PodeCancelar);       // rodando: Parar disponível
        Assert.False(esteira.PodeReexecutar);    // e Reexecutar não

        Render(new PainelView(), vm);
    }

    /// <summary>
    /// A grade divide a largura dentro do layout: as fileiras terminam na mesma borda do
    /// cartão de perfil, e o cartão aberto fica sozinho na linha, de ponta a ponta.
    /// </summary>
    [AvaloniaFact]
    public void PainelView_alinha_cartoes_com_o_perfil_e_abre_na_linha_inteira()
    {
        var main = new MainViewModel(new FakeDialogs());
        var cartoes = Enumerable.Range(1, 5).Select(i => new CartaoRepoViewModel(
            new Repo { Id = "r" + i, Name = "Repo " + i }, new RepoStatus { Branch = "main" }, "#4F8CFF", main)
        { CiSituacao = "nenhum" }).ToList();

        var vm = new PainelViewModel("Todos", "", cartoes, main)
        {
            Perfil = new PerfilViewModel("GFBmsoft", new[] { cartoes[0].Repo }),
        };

        var window = new Window { Width = 1000, Height = 700, Content = new PainelView { DataContext = vm } };
        window.Show();
        window.UpdateLayout();

        Panel Moldura(CartaoRepoViewModel c) => window.GetVisualDescendants().OfType<Panel>()
            .First(b => b.Classes.Contains("cartaoMoldura") && ReferenceEquals(b.DataContext, c));

        double Direita(Visual v) => v.TranslatePoint(new Point(v.Bounds.Width, 0), window)!.Value.X;

        var perfil = window.GetVisualDescendants().OfType<Border>().First(b => b.Classes.Contains("card") && b.IsVisible);

        // fileira cheia: o último cartão termina onde o perfil termina
        var primeiraFileira = cartoes.Take(3).Select(Moldura).ToList();
        Assert.Equal(Direita(perfil), Direita(primeiraFileira[^1]), 0);
        Assert.Equal(primeiraFileira[0].Bounds.Width, primeiraFileira[1].Bounds.Width, 1);

        // aberto: sozinho na fileira, encostado à esquerda e com teto de largura — em
        // tela larga o passo a passo da esteira não estica junto com a janela
        cartoes[1].Expandido = true;
        window.UpdateLayout();
        var aberto = Moldura(cartoes[1]);
        double Esquerda(Visual v) => v.TranslatePoint(new Point(0, 0), window)!.Value.X;
        Assert.Equal(Esquerda(perfil), Esquerda(aberto), 0);
        Assert.Equal(System.Math.Min(perfil.Bounds.Width, 860), aberto.Bounds.Width, 0);

        // e os vizinhos não dividem a linha com ele
        var antes = Moldura(cartoes[0]);
        var depois = Moldura(cartoes[2]);
        Assert.True(aberto.TranslatePoint(new Point(0, 0), window)!.Value.Y > antes.TranslatePoint(new Point(0, 0), window)!.Value.Y);
        Assert.True(depois.TranslatePoint(new Point(0, 0), window)!.Value.Y > aberto.TranslatePoint(new Point(0, 0), window)!.Value.Y);

        window.Close();
    }

    /// <summary>
    /// O cartão fechado não monta a parte de baixo (esteira, caixa de workflow e os botões):
    /// escondida com IsVisible ela era construída em todos, e com sessenta repositórios isso
    /// prendia a tela por segundos ao abrir o app. Abrir monta; fechar desmonta.
    /// </summary>
    [AvaloniaFact]
    public void Cartao_fechado_nao_monta_a_parte_aberta()
    {
        var main = new MainViewModel(new FakeDialogs());
        var cartoes = Enumerable.Range(1, 3).Select(i => new CartaoRepoViewModel(
            new Repo { Id = "r" + i, Name = "Repo " + i }, new RepoStatus { Branch = "main" }, "#4F8CFF", main)
        { CiSituacao = "nenhum" }).ToList();

        var vm = new PainelViewModel("Todos", "", cartoes, main);
        var window = new Window { Width = 1000, Height = 700, Content = new PainelView { DataContext = vm } };
        window.Show();
        window.UpdateLayout();

        int BotoesAbrir() => window.GetVisualDescendants().OfType<TextBlock>().Count(t => t.Text == "Abrir repositório");

        Assert.Equal(0, BotoesAbrir());

        cartoes[1].Expandido = true;
        window.UpdateLayout();
        Assert.Equal(1, BotoesAbrir());
        Assert.Contains(window.GetVisualDescendants().OfType<TextBlock>(),
            t => t.Text == "Este repositório não tem esteira (GitHub Actions)." && t.IsEffectivelyVisible);

        cartoes[1].Expandido = false;
        window.UpdateLayout();
        Assert.Equal(0, BotoesAbrir());

        // desmontar não pode apagar a escolha da caixa de workflow: o SelectedItem é de mão
        // dupla, e a caixa saindo da tela gravava nulo de volta, e o Executar perdia o alvo
        var esteira = new EsteiraViewModel("", "main", "", "Repo 1", visiveis: 1, somenteBranch: true);
        var build = new GRepos.Services.GitHubService.Workflow { Id = 7, Nome = "build" };
        esteira.Workflows = new System.Collections.ObjectModel.ObservableCollection<GRepos.Services.GitHubService.Workflow>
            { new() { Id = 6, Nome = "release" }, build };
        esteira.WorkflowEscolhido = build;
        cartoes[0].CiSituacao = "sucesso";
        cartoes[0].Esteira = esteira;

        cartoes[0].Expandido = true;
        window.UpdateLayout();
        Assert.Same(build, window.GetVisualDescendants().OfType<ComboBox>().Single().SelectedItem);

        cartoes[0].Expandido = false;
        window.UpdateLayout();
        Assert.Same(build, esteira.WorkflowEscolhido);

        cartoes[0].Expandido = true;
        window.UpdateLayout();
        Assert.Same(build, window.GetVisualDescendants().OfType<ComboBox>().Single().SelectedItem);

        window.Close();
    }

    /// <summary>O Obter do painel fica cinza enquanto outro Obter roda, como o da barra da árvore.</summary>
    [AvaloniaFact]
    public void Obter_do_painel_fica_cinza_durante_outro_obter()
    {
        var main = new MainViewModel(new FakeDialogs());
        var cartoes = Enumerable.Range(1, 2).Select(i => new CartaoRepoViewModel(
            new Repo { Id = "r" + i, Name = "Repo " + i }, new RepoStatus { Branch = "main" }, "#4F8CFF", main)
        { CiSituacao = "nenhum" }).ToList();
        var vm = new PainelViewModel("Módulos", "", cartoes, main);

        var window = new Window { Width = 1000, Height = 700, DataContext = main, Content = new PainelView { DataContext = vm } };
        window.Show();
        window.UpdateLayout();

        var obter = window.GetVisualDescendants().OfType<Button>().Single(b => b.Command == vm.ObterCommand);
        Assert.True(obter.IsEnabled);

        main.Scanning = true;
        Assert.False(obter.IsEnabled);

        main.Scanning = false;
        Assert.True(obter.IsEnabled);
        window.Close();
    }

    [AvaloniaFact]
    public void PainelView_monta_vazio()
    {
        Render(new PainelView(), new PainelViewModel("Grupo novo", "", System.Array.Empty<CartaoRepoViewModel>()));
    }

    [AvaloniaFact]
    public void NovidadesWindow_monta_com_versoes_e_notas()
    {
        var vm = new NovidadesViewModel();
        vm.Versoes.Add(new VersaoViewModel
        {
            Release = new GRepos.Services.Release
            {
                Tag = "1.0.0.9",
                Nome = "GRepos 1.0.0.9",
                Publicada = System.DateTime.UtcNow.AddHours(-2),
                Notas = "## Downloads\n\n- `GRepos-1.0.0.9.exe`: precisa do " +
                        "[.NET 8](https://dotnet.microsoft.com) instalado.\n\n" +
                        "## Mudanças\n\n- Corrige o **modo portátil**\n- Ícone no rodapé\n\n" +
                        "```\ndotnet test\n```\n\n> nota de rodapé",
            },
            EmUso = true,
        });
        vm.Selecionada = vm.Versoes[0];

        var window = new NovidadesWindow { DataContext = vm, Width = 820, Height = 600 };
        window.Show();
        window.Measure(new Size(820, 600));
        window.Arrange(new Rect(0, 0, 820, 600));
        window.Close();
    }

    [AvaloniaFact]
    public void MarkdownView_monta_todos_os_tipos_de_bloco()
    {
        var view = new MarkdownView
        {
            Markdown = "# Título\n\nParágrafo com **negrito**, *itálico*, `código` e " +
                       "[link](https://exemplo.dev).\n\n" +
                       "- item um\n  - subitem\n1. numerado\n\n> citação\n\n---\n\n```\nvar x = 1;\n```",
        };

        Render(view, new object());
    }

    /// <summary>O texto de um botão, com ou sem glifo ao lado.</summary>
    internal static string? TextoDo(Button b) =>
        b.Content as string ?? (b.Content as StackPanel)?.Children.OfType<TextBlock>().LastOrDefault()?.Text;

    internal static EsteiraViewModel EsteiraPopulada()
    {
        // sem slug nada vai à API: nem a escolha do cartão nem a consulta periódica
        var vm = new EsteiraViewModel("", "main", "GFBmsoft", "Financeiro") { Subtitulo = "bmsoft/financeiro" };

        // cartões e passos populados: é o que constrói os ItemTemplates de verdade. A lista
        // entra pelo mesmo caminho do carregamento (30 da API, 6 na tela), como na EV18
        var execucoes = System.Linq.Enumerable.Range(0, 30).Select(i => new GRepos.Services.CiExecucao
        {
            Id = 30 - i, Numero = 113 - i, Situacao = i == 0 ? "falha" : "sucesso", Workflow = "build",
            Titulo = i % 2 == 0 ? "fix: Seta da bandeja do Windows achada pelo nome do processo" : "Fix missing files",
            Branch = i % 2 == 0 ? "1.0.0.57" : "main", Autor = "GFBmsoft",
            Url = "https://github.com/x/y/actions/runs/1",
            Criada = System.DateTime.UtcNow.AddMinutes(-12 - 60 * i),
        }).ToList();
        EsteiraTests.Alimentar(vm, execucoes);
        Assert.Same(vm.Execucoes[0], vm.Selecionada);

        vm.Jobs.Add(new CiJobViewModel
        {
            Job = new GRepos.Services.CiJob { Nome = "build", Situacao = "falha" },
            Etapas =
            {
                new CiEtapaViewModel { Etapa = new GRepos.Services.CiEtapa { Numero = 1, Nome = "Checkout", Situacao = "sucesso", Duracao = System.TimeSpan.FromSeconds(4) } },
                new CiEtapaViewModel { Etapa = new GRepos.Services.CiEtapa { Numero = 2, Nome = "dotnet test", Situacao = "falha", Duracao = System.TimeSpan.FromSeconds(83) } },
                new CiEtapaViewModel { Etapa = new GRepos.Services.CiEtapa { Numero = 3, Nome = "Artefato (runtime)", Situacao = "pulado" } },
            },
        });

        // log do passo aberto e artefatos: os templates novos também precisam montar
        var quebrado = vm.Jobs[0].Etapas[1];
        quebrado.LogAberto = true;
        quebrado.MostrarLog(new GRepos.Services.LogDoPasso
        {
            Texto = "$ dotnet test\n✕ Process completed with exit code 1.", Erros = { "Process completed with exit code 1." },
        });
        vm.Artefatos = new System.Collections.ObjectModel.ObservableCollection<ArtefatoViewModel>
        {
            new() { Artefato = new GRepos.Services.Artefato { Id = 7, Nome = "GRepos-standalone", Tamanho = 96_615_044 } },
            new() { Artefato = new GRepos.Services.Artefato { Id = 8, Nome = "antigo", Expirado = true } },
        };
        Assert.True(vm.TemArtefatos);

        // o texto do ritmo só aparece com a consulta periódica ligada, e é ele que faltava
        // caber no rodapé (EV18). IniciarAsync também busca os workflows na API: aqui o
        // timer é ligado direto, e sem slug o ciclo dele não consulta nada
        var timer = (Avalonia.Threading.DispatcherTimer)typeof(EsteiraViewModel)
            .GetField("_timer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .GetValue(vm)!;
        timer.Start();
        Assert.NotEmpty(vm.RitmoTexto);
        return vm;
    }

    [AvaloniaFact]
    public void EsteiraWindow_monta_com_execucoes_e_passos()
    {
        var vm = EsteiraPopulada();
        try
        {
            var window = new EsteiraWindow { DataContext = vm, Width = 900, Height = 640 };
            window.Show();
            window.Measure(new Size(900, 640));
            window.Arrange(new Rect(0, 0, 900, 640));
            window.Close();
        }
        finally
        {
            vm.Parar();
        }
    }

    /// <summary>
    /// Com o arraste na árvore, o clique passou a valer ao soltar o botão. Precisa
    /// continuar selecionando o repositório e recolhendo o grupo como antes — e o aperto
    /// sozinho não pode mais fazer nada, senão arrastar um grupo já o recolheria.
    /// </summary>
    [AvaloniaFact]
    public void Clique_na_arvore_vale_ao_soltar_e_o_destino_do_arraste_fica_destacado()
    {
        var window = new MainWindow { Width = 900, Height = 600 };
        var vm = (MainViewModel)window.DataContext!;
        var grupo = vm.CreateGroup("DBISAM", "#E07B00");
        vm.AddRepository(@"C:\repos\Financeiro", "Financeiro", grupo);
        vm.AddRepository(@"C:\repos\Solto", "Solto", null);
        vm.RebuildTree();

        window.Show();
        window.Measure(new Size(900, 600));
        window.Arrange(new Rect(0, 0, 900, 600));
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var arvore = window.FindControl<ListBox>("TreeList")!;

        Point CentroDe(SidebarNode no)
        {
            var item = arvore.ContainerFromItem(no)!;
            return item.TranslatePoint(new Point(item.Bounds.Width / 2, item.Bounds.Height / 2), window)!.Value;
        }

        // repositório: apertar não seleciona, soltar seleciona
        var repo = vm.Tree.OfType<RepoNode>().Single(r => r.Name == "Financeiro");
        window.MouseDown(CentroDe(repo), MouseButton.Left);
        Assert.Null(vm.SelectedNode);
        window.MouseUp(CentroDe(repo), MouseButton.Left);
        Assert.Equal("Financeiro", vm.SelectedNode?.Name);

        // grupo: o clique inteiro recolhe, como antes
        var no = vm.Tree.OfType<GroupNode>().Single(g => g.Name == "DBISAM");
        window.MouseDown(CentroDe(no), MouseButton.Left);
        Assert.False(vm.Groups.Single(g => g.Id == grupo).Collapsed);
        window.MouseUp(CentroDe(no), MouseButton.Left);
        Assert.True(vm.Groups.Single(g => g.Id == grupo).Collapsed);

        // a moldura de destino é só um estado do nó: liga e a linha é redesenhada sem erro
        var destino = vm.Tree.OfType<GroupNode>().Single(g => g.Name == "DBISAM");
        destino.AlvoDeSoltar = true;
        vm.Tree.OfType<PainelNode>().Single().AlvoDeSoltar = true;
        window.Measure(new Size(900, 600));
        window.Arrange(new Rect(0, 0, 900, 600));

        window.Close();
    }

    /// <summary>
    /// Digitar o código da cor muda a amostra na hora. Antes só mudava ao sair do campo,
    /// e parecia que o valor digitado não fazia nada.
    /// </summary>
    [AvaloniaFact]
    public void Digitar_o_codigo_da_cor_muda_a_amostra_sem_sair_do_campo()
    {
        var janela = new GroupWindow("Editar grupo", "Fiscal", "#1F9D55");
        janela.Show();
        janela.Measure(new Size(420, 330));
        janela.Arrange(new Rect(0, 0, 420, 330));

        var seletor = janela.GetVisualDescendants().OfType<GRepos.Controls.SeletorDeCor>().Single();
        var hex = janela.GetVisualDescendants().OfType<TextBox>().Single(t => t.Text == "#1F9D55");
        var bolinhas = janela.GetVisualDescendants().OfType<Button>().Where(b => b.Tag is string).ToList();

        hex.Text = "#0078d7"; // minúsculas também valem
        Assert.Equal("#0078D7", seletor.Cor);
        Assert.DoesNotContain(bolinhas, b => b.BorderThickness.Top > 0); // não é uma das cores de atalho

        // código pela metade não é cor: fica valendo a última válida
        hex.Text = "#0078";
        Assert.Equal("#0078D7", seletor.Cor);

        // uma das cores de atalho, digitada: a bolinha dela acende
        hex.Text = "#D93F3F";
        Assert.Equal("#D93F3F", seletor.Cor);
        Assert.Equal("#D93F3F", bolinhas.Single(b => b.BorderThickness.Top > 0).Tag);

        janela.Close();
    }

    /// <summary>
    /// A bolinha da cor continua na cor dela com o mouse em cima. O hover da pílula pinta o
    /// fundo com o contorno, e o contorno da bolinha é branco: ela ficava branca.
    /// </summary>
    [AvaloniaFact]
    public void Bolinha_da_cor_nao_muda_com_o_mouse_em_cima()
    {
        var janela = new GroupWindow("Editar grupo", "Fiscal", "#1F9D55");
        janela.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var bolinha = janela.GetVisualDescendants().OfType<Button>().First(b => b.Tag is string c && c != "#1F9D55");
        Assert.Contains("amostra", bolinha.Classes);
        var fundo = bolinha.GetVisualDescendants().OfType<Avalonia.Controls.Presenters.ContentPresenter>().First();
        Avalonia.Media.Color? Cor() => (fundo.Background as Avalonia.Media.ISolidColorBrush)?.Color;
        var cor = Avalonia.Media.Color.Parse((string)bolinha.Tag!);
        Assert.Equal(cor, Cor());

        janela.MouseMove(bolinha.TranslatePoint(new Point(14, 14), janela)!.Value);
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.True(bolinha.IsPointerOver);
        Assert.Equal(cor, Cor());

        janela.Close();
    }

    internal static IssuesViewModel IssuesPopulado()
    {
        var bug = new GRepos.Services.Etiqueta("bug", "#d73a4a");
        var melhoria = new GRepos.Services.Etiqueta("enhancement", "#a2eeef");
        var agora = System.DateTime.UtcNow;

        var vm = new IssuesViewModel("", "GFBmsoft", "bm-api");
        vm.Aplicar(new[]
        {
            new GRepos.Services.Issue
            {
                Numero = 48, Titulo = "[Segurança] Rotas de leitura sem checagem de permissão", Autor = "GFBmsoft",
                Corpo = "As rotas de **leitura** respondem sem conferir a permissão.\n\n- HashPAF\n- Revenda",
                Comentarios = 2, Atualizada = agora.AddHours(-3), Etiquetas = { bug, melhoria },
                Responsaveis = { "WiliampBMsoft" },
            },
            new GRepos.Services.Issue
            {
                Numero = 47, Titulo = "SMTP e Discord sem validação de certificado TLS", Autor = "GFBmsoft",
                Atualizada = agora.AddDays(-1), Etiquetas = { bug },
            },
            new GRepos.Services.Issue { Numero = 41, Titulo = "Documentar o fluxo de transferência", Autor = "colega", Atualizada = agora.AddDays(-4) },
        }, new[] { new GRepos.Services.Issue { Numero = 10, Titulo = "Antiga", Aberta = false } });

        vm.Comentarios.Add(new ComentarioViewModel
        {
            Comentario = new GRepos.Services.Comentario { Autor = "WiliampBMsoft", Corpo = "Confirmado em produção.", Quando = agora.AddHours(-2) },
        });
        return vm;
    }

    [AvaloniaFact]
    public void IssuesWindow_monta_com_lista_etiquetas_e_comentarios()
    {
        var vm = IssuesPopulado();

        var window = new IssuesWindow { DataContext = vm, Width = 1080, Height = 700 };
        window.Show();
        window.Measure(new Size(1080, 700));
        window.Arrange(new Rect(0, 0, 1080, 700));

        Assert.Equal(3, vm.Lista.Count);
        Assert.Equal(2, vm.Etiquetas.Count);

        // um comentário próprio em edição e o formulário de issue: templates que só
        // existem nesses estados
        var meu = new ComentarioViewModel
        {
            Comentario = new GRepos.Services.Comentario { Id = 9, Autor = "GFBmsoft", Corpo = "Vou olhar." },
            Proprio = true,
        };
        vm.Editor.Itens.Add(meu);
        vm.Editor.EditarCommand.Execute(meu);
        window.Measure(new Size(1080, 700));
        window.Arrange(new Rect(0, 0, 1080, 700));
        Assert.True(meu.Editando);

        vm.Pessoas.MontarEditor(new[] { "GFBmsoft" }, new[] { new GRepos.Services.Marco(1, "1.1") });
        window.Measure(new Size(1080, 700));
        window.Arrange(new Rect(0, 0, 1080, 700));
        Assert.True(vm.Pessoas.Editando);

        vm.MontarFormEtiquetas(new[] { "bug" });
        vm.NovaCommand.Execute(null);
        window.Measure(new Size(1080, 700));
        window.Arrange(new Rect(0, 0, 1080, 700));
        Assert.True(vm.Editando);

        window.Close();
    }



    [AvaloniaFact]
    public void PublicarRepoWindow_monta_com_donos_e_aviso_de_nome()
    {
        var vm = new PublicarRepoViewModel(@"C:\repos\Notas Fiscais", "GFBmsoft");
        vm.Donos.Add("BMSoft");
        vm.Nome = "nome inválido";

        var window = new PublicarRepoWindow { DataContext = vm };
        window.Show();
        window.Measure(new Size(480, 500));
        window.Arrange(new Rect(0, 0, 480, 500));
        Assert.True(vm.TemAvisoDoNome);
        window.Close();
    }

    [AvaloniaFact]
    public void SegredosWindow_monta_com_as_duas_listas_e_o_formulario()
    {
        var vm = new SegredosViewModel("GFBmsoft/GRepos", "GFBmsoft", "GRepos");
        vm.Aplicar(
            new[] { new GRepos.Services.ItemDeActions { Nome = "DEPLOY_TOKEN", Atualizado = System.DateTime.UtcNow } },
            new[] { new GRepos.Services.ItemDeActions { Nome = "AMBIENTE", Valor = "producao" } });

        var window = new SegredosWindow { DataContext = vm, Width = 900, Height = 600 };
        window.Show();
        vm.NovaVariavelCommand.Execute(null);
        vm.FormNome = "nome com espaço";
        window.Measure(new Size(900, 600));
        window.Arrange(new Rect(0, 0, 900, 600));
        Assert.True(vm.Editando);
        Assert.True(vm.TemProblemaNoNome);
        window.Close();
    }
    [AvaloniaFact]
    public void ReleasesWindow_monta_com_lista_arquivos_e_formulario()
    {
        var vm = new ReleasesViewModel("GFBmsoft/GRepos", "GFBmsoft", "GRepos");
        vm.Aplicar(new[]
        {
            new GRepos.Services.Release
            {
                Id = 2, Tag = "1.0.0.47", Nome = "GRepos 1.0.0.47", Rascunho = true, Notas = "## Novidades\n- log da esteira",
                Arquivos = { new GRepos.Services.ReleaseAsset { Id = 20, Nome = "GRepos-1.0.0.47.exe", Tamanho = 29_000_000 } },
            },
            new GRepos.Services.Release { Id = 1, Tag = "1.0.0.46", PreRelease = true, Publicada = System.DateTime.UtcNow },
        });

        var window = new ReleasesWindow { DataContext = vm, Width = 1040, Height = 680 };
        window.Show();
        window.Measure(new Size(1040, 680));
        window.Arrange(new Rect(0, 0, 1040, 680));
        Assert.True(vm.MostraDetalhe);
        Assert.True(vm.PodePublicar);

        // o formulário com um arquivo na lista de envio: template que só existe nele
        var arquivo = System.IO.Path.GetTempFileName();
        try
        {
            vm.EditarReleaseCommand.Execute(null);
            vm.AcrescentarArquivos(new[] { arquivo, arquivo });
            window.Measure(new Size(1040, 680));
            window.Arrange(new Rect(0, 0, 1040, 680));
            Assert.True(vm.Editando);
            Assert.Single(vm.FormArquivos);
        }
        finally
        {
            System.IO.File.Delete(arquivo);
        }

        window.Close();
    }
    /// <summary>As três abas do PR têm templates próprios: cada uma precisa ser montada.</summary>
    [AvaloniaFact]
    public void PullRequestsWindow_monta_as_abas_de_conversa_commits_e_arquivos()
    {
        var vm = PullRequestsComAbas();

        var window = new PullRequestsWindow { DataContext = vm, Width = 1120, Height = 720 };
        window.Show();
        foreach (var aba in new[] { 0, 1, 2 })
        {
            vm.Aba = aba;
            window.Measure(new Size(1120, 720));
            window.Arrange(new Rect(0, 0, 1120, 720));
        }

        Assert.Equal("Units/Boleto.pas", vm.ArquivoSelecionado!.Path);
        window.Close();
    }

    internal static PullRequestsViewModel PullRequestsComAbas()
    {
        var vm = PullRequestsPopulado();
        var agora = System.DateTime.UtcNow;

        vm.AplicarConversa(new[]
        {
            new GRepos.Services.Comentario { Autor = "colega", Tipo = "pediu mudanças", Corpo = "Falta tratar o **boleto vencido**.", Quando = agora.AddHours(-5) },
            new GRepos.Services.Comentario { Autor = "colega", Tipo = "comentou no código", Onde = "Units/Boleto.pas:42", Corpo = "Aqui estoura com nulo.", Quando = agora.AddHours(-4) },
            new GRepos.Services.Comentario { Autor = "GFBmsoft", Corpo = "Corrigido no último commit.", Quando = agora.AddHours(-3) },
            new GRepos.Services.Comentario { Autor = "colega", Tipo = "aprovou", Quando = agora.AddHours(-1) },
        });
        vm.AplicarCommits(new[]
        {
            new GRepos.Services.CommitDoPr { Sha = "302217b67e22", Assunto = "fix(boleto): ocultar campo do boleto online", Autor = "GFBmsoft", Quando = agora.AddHours(-6) },
            new GRepos.Services.CommitDoPr { Sha = "9a1c44e0b7aa", Assunto = "trata o boleto vencido", Autor = "GFBmsoft", Quando = agora.AddHours(-3) },
        });
        vm.AplicarArquivos(new[]
        {
            new GRepos.Services.ArquivoDoPr
            {
                Caminho = "Units/Boleto.pas", Status = "M", Adicionadas = 2, Removidas = 1,
                Patch = "@@ -1,3 +1,4 @@\n begin\n-  Valor := Base;\n+  Valor := Base * 1.02;\n+  Juros := Valor * Taxa;\n end;",
            },
            new GRepos.Services.ArquivoDoPr { Caminho = "img/logo.png", Status = "A" },
        });
        return vm;
    }

    internal static CompararViewModel CompararPopulado()
    {
        var vm = new CompararViewModel(new Repo { Id = "r1", Name = "Financeiro", Path = "" }, "develop", "imp/boleto", split: true);
        vm.Refs.Add("develop");
        vm.Refs.Add("imp/boleto");
        vm.Resumo = CompararViewModel.Descrever("develop", "imp/boleto", 1, 3, 2);
        vm.Arquivos.Add(new CommitFileViewModel { File = new CommitFile { Path = "Units/Boleto.pas", Added = 12, Removed = 3, Status = "M" } });
        vm.Arquivos.Add(new CommitFileViewModel { File = new CommitFile { Path = "Units/Juros.pas", Added = 40, Status = "A" } });
        vm.Diff.Title = "Units/Boleto.pas  (develop → imp/boleto)";
        vm.Diff.Load(
            "diff --git a/Units/Boleto.pas b/Units/Boleto.pas\n--- a/Units/Boleto.pas\n+++ b/Units/Boleto.pas\n" +
            "@@ -1,3 +1,4 @@\n begin\n-  Valor := Base;\n+  Valor := Base * 1.02;\n+  Juros := Valor * Taxa;\n end;\n");
        return vm;
    }

    [AvaloniaFact]
    public void CompararWindow_monta_com_arquivos_e_diff()
    {
        var window = new CompararWindow { DataContext = CompararPopulado(), Width = 1180, Height = 760 };
        window.Show();
        window.Measure(new Size(1180, 760));
        window.Arrange(new Rect(0, 0, 1180, 760));
        window.Close();
    }

    internal static LoteViewModel LotePopulado()
    {
        var vm = new LoteViewModel("DBISAM", new[]
        {
            new LoteItemViewModel
            {
                Repo = new Repo { Id = "r1", Name = "Financeiro" }, CorDoGrupo = "#DB4C9B",
                Status = new RepoStatus { Branch = "develop", Behind = 2 }, Situacao = "ok", Mensagem = "saiu de imp/boleto",
            },
            new LoteItemViewModel
            {
                Repo = new Repo { Id = "r2", Name = "NFCe" }, CorDoGrupo = "#DB4C9B",
                Status = new RepoStatus { Branch = "master", Ahead = 1, PendingFiles = 3 },
                Situacao = "erro", Mensagem = "há alterações locais que a operação sobrescreveria: commite ou guarde (stash) antes",
            },
            new LoteItemViewModel
            {
                Repo = new Repo { Id = "r3", Name = "SPED" }, CorDoGrupo = "#DB4C9B",
                Status = new RepoStatus { Branch = "master" }, Situacao = "pulado", Mensagem = "não tem essa branch",
            },
            new LoteItemViewModel
            {
                Repo = new Repo { Id = "r4", Name = "Testes" }, CorDoGrupo = "#4F8CFF",
                Status = new RepoStatus { Branch = "main" }, Marcado = false,
            },
        }, new MainViewModel(new FakeDialogs()));

        vm.Operacao = vm.Operacoes.Single(o => o.Operacao == GRepos.Services.OperacaoEmLote.Trocar);
        vm.Branches.Add("develop");
        vm.Branch = "develop";
        vm.Resumo = "1 feito(s), 1 pulado(s), 1 com erro";
        return vm;
    }

    [AvaloniaFact]
    public void LoteWindow_monta_com_repositorios_e_resultados()
    {
        var vm = LotePopulado();

        var window = new LoteWindow { DataContext = vm, Width = 760, Height = 580 };
        window.Show();
        window.Measure(new Size(760, 580));
        window.Arrange(new Rect(0, 0, 760, 580));

        Assert.Equal("Trocar de branch em 3 repositórios", vm.ExecutarRotulo);
        window.Close();
    }

    internal static WorktreesViewModel WorktreesPopulado()
    {
        var vm = new WorktreesViewModel(new Repo { Id = "r1", Name = "Financeiro", Path = @"D:\Repos\Financeiro" },
            new MainViewModel(new FakeDialogs()));

        vm.Lista.Add(new WorktreeItemViewModel
        {
            Worktree = new GRepos.Services.Worktree { Caminho = "D:/Repos/Financeiro", Branch = "develop", Head = "1111111aaaa", Principal = true },
            NoWorkspace = true,
        });
        vm.Lista.Add(new WorktreeItemViewModel
        {
            Worktree = new GRepos.Services.Worktree { Caminho = "D:/Repos/Financeiro-imp-boleto", Branch = "imp/boleto", Head = "2222222bbbb" },
        });
        vm.Lista.Add(new WorktreeItemViewModel
        {
            Worktree = new GRepos.Services.Worktree { Caminho = "D:/Repos/Financeiro-defeito-sped", Branch = "defeito/sped", Head = "3333333cccc", Orfa = true },
        });
        vm.Branches.Add("master");
        vm.NovaBranch = "master";
        return vm;
    }

    [AvaloniaFact]
    public void WorktreesWindow_monta_com_a_lista_e_o_formulario()
    {
        var vm = WorktreesPopulado();

        var window = new WorktreesWindow { DataContext = vm, Width = 760, Height = 500 };
        window.Show();
        window.Measure(new Size(760, 500));
        window.Arrange(new Rect(0, 0, 760, 500));

        Assert.Equal("Financeiro-master", System.IO.Path.GetFileName(vm.NovaPasta));
        window.Close();
    }

    internal static PaletaViewModel PaletaPopulada() => new(new[]
    {
        new GRepos.Services.ItemDaPaleta { Tipo = "ação", Titulo = "Obter", Detalhe = "fetch em Financeiro", Cor = "Accent" },
        new GRepos.Services.ItemDaPaleta { Tipo = "ação", Titulo = "Pull requests…", Detalhe = "ver, criar e mesclar em Financeiro", Cor = "Accent" },
        new GRepos.Services.ItemDaPaleta { Tipo = "repositório", Titulo = "Financeiro", Detalhe = "DBISAM · develop", Cor = "#DB4C9B" },
        new GRepos.Services.ItemDaPaleta { Tipo = "repositório", Titulo = "Financeiro MySQL", Detalhe = "MySQL · imp/boleto", Cor = "#4F8CFF" },
        new GRepos.Services.ItemDaPaleta { Tipo = "branch", Titulo = "feat/boleto-online", Detalhe = "trocar para ela", Cor = "Green" },
        new GRepos.Services.ItemDaPaleta { Tipo = "painel", Titulo = "Painel: DBISAM", Detalhe = "cartões dos repositórios do grupo", Cor = "#DB4C9B" },
    });

    [AvaloniaFact]
    public void PaletaWindow_monta_com_itens_e_o_enter_escolhe()
    {
        var vm = PaletaPopulada();
        var window = new PaletaWindow(vm);
        window.Show();
        window.Measure(new Size(620, 420));
        window.Arrange(new Rect(0, 0, 620, 420));

        window.KeyPressQwerty(PhysicalKey.ArrowDown, RawInputModifiers.None);
        Assert.Equal("Pull requests…", vm.Selecionado!.Titulo);

        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        Assert.Equal("Pull requests…", vm.Escolhido!.Titulo);
    }

    /// <summary>Um resultado de cada tipo; a resposta é pronta, então a busca termina na hora.</summary>
    internal static BuscaViewModel BuscaPopulada()
    {
        var lista = new System.Collections.Generic.Dictionary<string, string>(System.StringComparer.OrdinalIgnoreCase)
        {
            ["bmsoft/Financeiro"] = "fin",
        };
        var agora = System.DateTime.UtcNow;
        var vm = new BuscaViewModel("GFBmsoft", Task.FromResult<System.Collections.Generic.IReadOnlyDictionary<string, string>>(lista))
        {
            Consultar = (_, _) => Task.FromResult(new GRepos.Services.PaginaDaBusca(120, new[]
            {
                new GRepos.Services.ResultadoDaBusca { Repo = "bmsoft/Financeiro", Titulo = "Units/Boleto.pas", Trecho = "Juros := Valor * Taxa;", Url = "u1" },
                new GRepos.Services.ResultadoDaBusca { Repo = "bmsoft/Financeiro", Titulo = "Boleto online", Referencia = "97703ab", Autor = "GFBmsoft", Quando = agora.AddDays(-2) },
                new GRepos.Services.ResultadoDaBusca { Repo = "outra/Notas", Titulo = "Remessa com juros errados", Referencia = "#12", Estado = "aberta", Autor = "colega", Quando = agora.AddHours(-5) },
                new GRepos.Services.ResultadoDaBusca { Repo = "outra/Notas", Titulo = "Corrige juros", Referencia = "#13", Estado = "mesclado", Autor = "colega" },
            })),
        };
        _ = vm.CarregarAsync();
        vm.Texto = "juros";
        vm.BuscarCommand.Execute(null);
        return vm;
    }

    [AvaloniaFact]
    public void BuscaWindow_monta_com_resultados_e_o_enter_da_caixa_busca()
    {
        var vm = BuscaPopulada();
        var chamadas = 0;
        var consultar = vm.Consultar;
        vm.Consultar = (q, t) => { chamadas++; return consultar(q, t); };

        var window = new BuscaWindow(vm);
        window.Show();
        window.Measure(new Size(900, 640));
        window.Arrange(new Rect(0, 0, 900, 640));

        Assert.Equal(4, vm.Resultados.Count);
        Assert.True(vm.TemMais);
        Assert.True(vm.SelecionadoNaLista);

        window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
        Assert.Equal(1, chamadas);
        window.Close();
    }

    internal static ConflitoViewModel ConflitoPopulado()
    {
        var vm = new ConflitoViewModel("", "Units/Boleto.pas");
        vm.Montar(
            "procedure TBoleto.Calcular;\nbegin\n  Total := 0;\n" +
            "<<<<<<< HEAD\n  Valor := Base * 1.02; // reajuste\n=======\n  Valor := Base;\n  Juros := Valor * Taxa;\n>>>>>>> feat/juros\n" +
            "  Total := Total + Valor;\nend;\n\nprocedure TBoleto.Imprimir;\nbegin\n" +
            "<<<<<<< HEAD\n=======\n  Log('imprimindo');\n>>>>>>> feat/juros\n" +
            "  Relatorio.Print;\nend;\n");
        vm.Blocos[0].UsarAmbos();
        return vm;
    }

    [AvaloniaFact]
    public void ConflitoWindow_monta_com_blocos_resolvidos_e_pendentes()
    {
        var vm = ConflitoPopulado();

        var window = new ConflitoWindow { DataContext = vm, Width = 1040, Height = 720 };
        window.Show();
        window.Measure(new Size(1040, 720));
        window.Arrange(new Rect(0, 0, 1040, 720));

        Assert.Equal(2, vm.Blocos.Count);
        Assert.Equal(1, vm.Pendentes);
        window.Close();
    }

    internal static PullRequestsViewModel PullRequestsPopulado()
    {
        var vm = new PullRequestsViewModel(new ContextoPr("", "imp/boleto", "GFBmsoft", "Financeiro")
        {
            Destinos = new[] { "develop", "master" },
            TituloSugerido = "fix(boleto): ocultar campo do boleto online",
            NaoEnviados = 1,
        });

        vm.Aplicar(new[]
        {
            new GRepos.Services.PullRequest
            {
                Numero = 42, Titulo = "fix(boleto): ocultar campo do boleto online", Autor = "GFBmsoft",
                Origem = "feat/boleto", Destino = "develop", Sha = "abc",
                Corpo = "Fecha o **#40**.\n\n- oculta o campo\n- ajusta o relatório",
                Atualizado = System.DateTime.UtcNow.AddHours(-2),
            },
            new GRepos.Services.PullRequest
            {
                Numero = 41, Titulo = "Relatório de comissões", Autor = "colega", Rascunho = true,
                Origem = "imp/comissoes", Destino = "develop", Atualizado = System.DateTime.UtcNow.AddDays(-1),
            },
            new GRepos.Services.PullRequest
            {
                Numero = 39, Titulo = "Correção do SPED", Autor = "colega", Estado = "mesclado",
                Origem = "defeito/sped", Destino = "master", Atualizado = System.DateTime.UtcNow.AddDays(-3),
            },
        });

        vm.Lista[0].CiSituacao = "sucesso";
        vm.Lista[1].CiSituacao = "falha";
        var agora = System.DateTime.UtcNow;
        vm.AplicarVerificacoes(new[]
        {
            new GRepos.Services.Verificacao { Nome = "build", Situacao = "sucesso", Iniciada = agora.AddSeconds(-200), Concluida = agora.AddSeconds(-111) },
            new GRepos.Services.Verificacao { Nome = "testes", Situacao = "rodando", Iniciada = agora.AddSeconds(-40), RunId = 7 },
        });
        vm.Verificacoes[1].Passo = "passo 4 de 10: Testes";
        vm.Detalhe = new GRepos.Services.PullRequest
        {
            Numero = 42, Commits = 3, Arquivos = 5, Adicionadas = 120, Removidas = 30, Mesclagem = "clean",
            Corpo = "Fecha o **#40**.\n\n- oculta o campo\n- ajusta o relatório",
        };
        return vm;
    }

    [AvaloniaFact]
    public void PullRequestsWindow_monta_com_lista_detalhe_e_formulario()
    {
        var vm = PullRequestsPopulado();

        var window = new PullRequestsWindow { DataContext = vm, Width = 940, Height = 640 };
        window.Show();
        window.Measure(new Size(940, 640));
        window.Arrange(new Rect(0, 0, 940, 640));

        Assert.True(vm.MostraDetalhe);
        Assert.True(vm.PodeMesclar);

        // editor de responsáveis, revisores e marco aberto: o template das pessoas também monta
        vm.Pessoas.Mostrar(42, new[] { "GFBmsoft" }, new[] { "ana" }, new GRepos.Services.Marco(3, "1.1"));
        vm.Pessoas.MontarEditor(new[] { "GFBmsoft", "bia" }, new[] { new GRepos.Services.Marco(3, "1.1") });
        window.Measure(new Size(940, 640));
        window.Arrange(new Rect(0, 0, 940, 640));
        Assert.Equal(3, vm.Pessoas.Pessoas.Count);
        Assert.True(vm.PodeTrazer is false); // sem a pasta do repositório não há o que trazer

        // o formulário de PR novo usa outros controles: precisa ser montado também
        vm.NovoCommand.Execute(null);
        window.Measure(new Size(940, 640));
        window.Arrange(new Rect(0, 0, 940, 640));
        Assert.True(vm.Criando);

        window.Close();
    }

    /// <summary>
    /// Depois de criar, a janela diz que criou e oferece abrir no GitHub; o Mesclar fica sem
    /// destaque. Antes ela só passava para o detalhe, com o Mesclar em negrito como próximo
    /// passo, e um PR foi mesclado 16 s depois de criado, sem revisão.
    /// </summary>
    [AvaloniaFact]
    public void PR_criado_avisa_e_o_Mesclar_nao_e_o_destaque()
    {
        var vm = PullRequestsPopulado();
        var window = new PullRequestsWindow { DataContext = vm, Width = 940, Height = 640 };
        window.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();

        var mesclar = window.GetVisualDescendants().OfType<Button>().Single(b => b.Command == vm.MesclarCommand);
        Assert.DoesNotContain("primary", mesclar.Classes);
        Assert.Contains("roxo", mesclar.Classes);

        var abrir = window.GetVisualDescendants().OfType<Button>().Single(b => b.Command == vm.AbrirInfoNoGitHubCommand);
        Assert.False(abrir.IsEffectivelyVisible);
        vm.Info = "Pull request #43 criado de imp/boleto para develop.";
        vm.InfoUrl = "https://github.com/bmsoftsistemas/Financeiro/pull/43";
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.True(abrir.IsEffectivelyVisible);

        // a faixa limpa leva o endereço junto: a próxima mensagem não herda o link
        vm.Info = "";
        Assert.Equal("", vm.InfoUrl);
        vm.Info = "O repositório está agora na branch imp/boleto.";
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.False(abrir.IsEffectivelyVisible);
        window.Close();
    }

    [Fact]
    public void Revisoes_contam_pela_ultima_de_cada_pessoa()
    {
        const string json = """
            [
              { "user": { "login": "ana" }, "state": "APPROVED" },
              { "user": { "login": "ana" }, "state": "CHANGES_REQUESTED" },
              { "user": { "login": "bia" }, "state": "APPROVED" },
              { "user": { "login": "caio" }, "state": "COMMENTED", "body": "boa" },
              { "user": { "login": "davi" }, "state": "APPROVED" },
              { "user": { "login": "davi" }, "state": "DISMISSED" }
            ]
            """;
        Assert.Equal((1, 1), GRepos.Services.GitHubService.SituacaoDasRevisoes(json));
        Assert.Equal((0, 0), GRepos.Services.GitHubService.SituacaoDasRevisoes("[]"));

        Assert.Contains("ainda não tem revisão aprovada", PullRequestsViewModel.AvisoDeRevisao(0, 0));
        Assert.Contains("um pedido de mudanças", PullRequestsViewModel.AvisoDeRevisao(1, 1));
        Assert.Contains("2 pedidos de mudanças", PullRequestsViewModel.AvisoDeRevisao(0, 2));
        Assert.Equal("", PullRequestsViewModel.AvisoDeRevisao(1, 0));
    }

    /// <summary>O aviso da confirmação vem em faixa amarela, acima do texto; sem aviso, a janela de sempre.</summary>
    [AvaloniaFact]
    public void Confirmacao_com_aviso_mostra_a_faixa_amarela()
    {
        var comAviso = new ConfirmWindow("Mesclar pull request", "Mesclar #42?", aviso: PullRequestsViewModel.AvisoDeRevisao(0, 0));
        comAviso.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        var faixa = comAviso.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "AvisoDaConfirmacao");
        Assert.True(faixa.IsEffectivelyVisible);
        Assert.Contains(faixa.GetVisualDescendants().OfType<TextBlock>(), t => t.Text!.Contains("revisão aprovada"));
        comAviso.Close();

        var semAviso = new ConfirmWindow("Mesclar pull request", "Mesclar #42?");
        semAviso.Show();
        Avalonia.Threading.Dispatcher.UIThread.RunJobs();
        Assert.DoesNotContain(semAviso.GetVisualDescendants().OfType<Border>(), b => b.Name == "AvisoDaConfirmacao");
        semAviso.Close();
    }

    [AvaloniaFact]
    public void CtrlF_leva_o_foco_ao_filtro_e_Esc_limpa()
    {
        var window = new MainWindow();
        window.Show();
        window.Measure(new Size(1400, 900));
        window.Arrange(new Rect(0, 0, 1400, 900));

        var caixa = window.FindControl<TextBox>("CaixaFiltro");
        Assert.NotNull(caixa);
        Assert.False(caixa!.IsFocused);

        window.KeyPressQwerty(PhysicalKey.F, RawInputModifiers.Control);
        Assert.True(caixa.IsFocused);

        caixa.Text = "finan";
        window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None);
        Assert.True(string.IsNullOrEmpty(caixa.Text));

        window.Close();
    }

    /// <summary>
    /// Grupos por pasta com itens: o template do item mora dentro do template do grupo
    /// e pega o comando da janela — binding errado ali só aparece com a lista montada.
    /// </summary>
    [AvaloniaFact]
    public void BranchesWindow_monta_com_grupos_populados()
    {
        var window = new BranchesWindow(new MainViewModel(new FakeDialogs()), DemoRepo());
        var vm = (BranchesViewModel)window.DataContext!;

        BranchItemViewModel Item(string nome, bool remota = false, bool head = false) => new()
        {
            Branch = new Branch { Name = nome, IsRemote = remota, IsHead = head, Upstream = remota ? null : "origin/" + nome, Subject = "assunto" },
            Tipo = GRepos.Services.GitFlow.Classificar(GRepos.Services.GitFlow.SemRemoto(nome, remota)),
        };

        vm.GruposLocais = BranchesViewModel.Agrupar(new[] { Item("develop", head: true), Item("master"), Item("feat/cartaopix"), Item("fix/FNOBS") });
        vm.GruposRemotos = BranchesViewModel.Agrupar(new[] { Item("origin/develop", true), Item("origin/fix/6329_email", true) });
        vm.GruposLocais[1].Recolhido = true;

        window.Show();
        window.Measure(new Size(780, 640));
        window.Arrange(new Rect(0, 0, 780, 640));
        window.Close();
    }

    [AvaloniaFact]
    public void MainWindow_abre_com_a_arvore_e_a_barra()
    {
        var window = new MainWindow();
        window.Show();
        window.Measure(new Size(1400, 900));
        window.Arrange(new Rect(0, 0, 1400, 900));
        window.Close();
    }
}
