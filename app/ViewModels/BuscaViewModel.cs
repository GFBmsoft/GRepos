using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GRepos.Services;

namespace GRepos.ViewModels;

/// <summary>Uma linha do resultado, como a lista mostra.</summary>
public sealed class ResultadoDaBuscaViewModel
{
    public ResultadoDaBusca Resultado { get; init; } = new();

    /// <summary>O repositório da lista com este remoto; vazio quando ele não está na lista.</summary>
    public string RepoId { get; init; } = "";

    public bool NaLista => RepoId.Length > 0;
    public string Titulo => Resultado.Titulo;
    public string Trecho => Resultado.Trecho;
    public bool TemTrecho => Trecho.Length > 0;

    /// <summary>A cor do estado na issue e no PR, como no GitHub; arquivo e commit não têm estado.</summary>
    public string Cor => Resultado.Estado switch
    {
        "aberta" or "aberto" => "Green",
        "fechada" or "mesclado" => "Purple",
        "fechado" => "Red",
        "rascunho" => "TextDim",
        _ => "Accent",
    };

    public string Rodape => string.Join(" · ", new[]
    {
        Resultado.Repo, Resultado.Referencia, Resultado.Estado, Resultado.Autor, Rotulos.Quando(Resultado.Quando),
    }.Where(p => p.Length > 0));

    public string Tooltip => $"{Resultado.Repo} {Resultado.Referencia}".TrimEnd() + $"\n{Titulo}\n" +
        (NaLista ? "Está na sua lista: \"Ir para o repositório\" abre ele aqui. " : "") +
        "Dois cliques abrem no GitHub.";
}

/// <summary>
/// Busca entre repositórios (o "gh search"): código, commits, issues e PRs, nos donos dos
/// repositórios da lista. Os resultados de um repositório da lista levam a ele no app.
/// </summary>
public sealed partial class BuscaViewModel : ObservableObject
{
    private readonly string _usuario;
    private readonly Task<IReadOnlyDictionary<string, string>> _reposDaLista;
    private IReadOnlyDictionary<string, string> _repos = new Dictionary<string, string>();
    private IReadOnlyList<string> _donos = Array.Empty<string>();

    // a busca que ainda vale: trocar de aba no meio de uma não deixa a anterior chegar por último
    private int _rodada;
    private string _consultaFeita = "";
    private TipoDeBusca _tipoFeito;

    /// <param name="usuario">A conta do token.</param>
    /// <param name="reposDaLista">"dono/repo" → id, dos repositórios da lista que estão no GitHub.</param>
    public BuscaViewModel(string usuario, Task<IReadOnlyDictionary<string, string>> reposDaLista)
    {
        _usuario = usuario;
        _reposDaLista = reposDaLista;
        Consultar = (consulta, tipo) => GitHubService.BuscarNoGitHubAsync(consulta, tipo, _usuario);
    }

    /// <summary>A rede; os testes trocam por uma resposta pronta.</summary>
    internal Func<string, TipoDeBusca, Task<PaginaDaBusca>> Consultar { get; set; }

    /// <summary>Pede à janela para fechar (depois de "Ir para o repositório").</summary>
    public event Action? Fechar;

    /// <summary>O repositório que o app abre quando a janela fecha.</summary>
    public string Escolhido { get; private set; } = "";

    [ObservableProperty] private string _texto = "";
    [ObservableProperty] private TipoDeBusca _tipo = TipoDeBusca.Codigo;
    [ObservableProperty] private ObservableCollection<ResultadoDaBuscaViewModel> _resultados = new();
    [ObservableProperty] private ResultadoDaBuscaViewModel? _selecionado;
    [ObservableProperty] private bool _buscando;
    [ObservableProperty] private string _erro = "";
    [ObservableProperty] private string _subtitulo = "Lendo os remotos dos repositórios da lista…";
    [ObservableProperty] private int _total;

    public bool EmCodigo => Tipo == TipoDeBusca.Codigo;
    public bool EmCommits => Tipo == TipoDeBusca.Commits;
    public bool EmIssues => Tipo == TipoDeBusca.Issues;
    public bool EmPrs => Tipo == TipoDeBusca.PullRequests;

    public bool TemErro => Erro.Length > 0;
    public bool TemSelecao => Selecionado is not null;
    public bool SelecionadoNaLista => Selecionado?.NaLista == true;
    public bool Vazio => !Buscando && Erro.Length == 0 && Resultados.Count == 0;
    public bool TemMais => Total > Resultados.Count;

    public string TextoVazio => _consultaFeita.Length == 0
        ? "Digite o que procurar e tecle Enter. Valem os filtros do GitHub, como repo:, path:, language: e author:."
        : "Nada encontrado.";

    public string Resumo => Resultados.Count == 0 ? ""
        : TemMais ? $"{Total} resultados; aqui os {Resultados.Count} primeiros."
        : Total == 1 ? "1 resultado." : $"{Total} resultados.";

    partial void OnTipoChanged(TipoDeBusca value)
    {
        OnPropertyChanged(nameof(EmCodigo));
        OnPropertyChanged(nameof(EmCommits));
        OnPropertyChanged(nameof(EmIssues));
        OnPropertyChanged(nameof(EmPrs));
    }

    partial void OnErroChanged(string value)
    {
        OnPropertyChanged(nameof(TemErro));
        OnPropertyChanged(nameof(Vazio));
    }

    partial void OnBuscandoChanged(bool value) => OnPropertyChanged(nameof(Vazio));

    partial void OnSelecionadoChanged(ResultadoDaBuscaViewModel? value)
    {
        OnPropertyChanged(nameof(TemSelecao));
        OnPropertyChanged(nameof(SelecionadoNaLista));
    }

    /// <summary>Os donos saem dos remotos: a janela abre antes, e a busca espera por eles.</summary>
    public async Task CarregarAsync()
    {
        try
        {
            _repos = await _reposDaLista;
        }
        catch (Exception e)
        {
            Erro = e.Message;
        }

        _donos = _repos.Keys.Select(s => s.Split('/')[0])
            .Distinct(StringComparer.OrdinalIgnoreCase).Order(StringComparer.OrdinalIgnoreCase).ToList();
        Subtitulo = _donos.Count == 0
            ? "Nenhum repositório da lista está no GitHub: a busca vale para o GitHub inteiro."
            : $"Nos repositórios de {MensagensGit.Nomes(_donos)}. O código é o da branch padrão de cada um.";
    }

    [RelayCommand]
    private Task Buscar() => BuscarAgoraAsync();

    [RelayCommand]
    private Task Mostrar(TipoDeBusca tipo)
    {
        if (tipo == Tipo && _consultaFeita.Length > 0) return Task.CompletedTask;
        Tipo = tipo;
        return Texto.Trim().Length > 0 ? BuscarAgoraAsync() : Task.CompletedTask;
    }

    private async Task BuscarAgoraAsync()
    {
        if (Texto.Trim().Length == 0) return;
        if (_usuario.Length == 0)
        {
            Erro = "Para buscar no GitHub, cadastre a sua conta em Configurações → Contas.";
            return;
        }

        var rodada = ++_rodada;
        var consulta = GitHubService.MontarConsulta(Texto, Tipo, _donos);
        var tipo = Tipo;
        Buscando = true;
        Erro = "";
        try
        {
            var pagina = await Consultar(consulta, tipo);
            if (rodada != _rodada) return;

            _consultaFeita = consulta;
            _tipoFeito = tipo;
            Total = pagina.Total;
            Resultados = new ObservableCollection<ResultadoDaBuscaViewModel>(pagina.Itens.Select(r => new ResultadoDaBuscaViewModel
            {
                Resultado = r,
                RepoId = _repos.TryGetValue(r.Repo, out var id) ? id : "",
            }));
            Selecionado = Resultados.FirstOrDefault();
        }
        catch (Exception e)
        {
            if (rodada != _rodada) return;
            Erro = e.Message;
            Resultados = new ObservableCollection<ResultadoDaBuscaViewModel>();
            Total = 0;
        }
        finally
        {
            if (rodada == _rodada) Buscando = false;
            OnPropertyChanged(nameof(Vazio));
            OnPropertyChanged(nameof(TemMais));
            OnPropertyChanged(nameof(Resumo));
            OnPropertyChanged(nameof(TextoVazio));
        }
    }

    [RelayCommand]
    private void AbrirNoGitHub()
    {
        if (Selecionado is { } r) PendenciaViewModel.AbrirSemErro(r.Resultado.Url);
    }

    /// <summary>A mesma busca na página do GitHub: lá dá para ver além dos primeiros.</summary>
    [RelayCommand]
    private void VerTudoNoGitHub()
    {
        if (_consultaFeita.Length > 0) PendenciaViewModel.AbrirSemErro(GitHubService.UrlDaBusca(_consultaFeita, _tipoFeito));
    }

    [RelayCommand]
    private void IrParaRepositorio()
    {
        if (Selecionado is not { NaLista: true } r) return;
        Escolhido = r.RepoId;
        Fechar?.Invoke();
    }
}
