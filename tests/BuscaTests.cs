using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GRepos.Models;
using GRepos.Services;
using GRepos.ViewModels;
using Xunit;

namespace GRepos.Tests;

/// <summary>Busca entre repositórios (o "gh search"): a consulta, a leitura das respostas e a janela.</summary>
public class BuscaTests
{
    private static readonly string[] Donos = { "bmsoft", "GFBmsoft" };

    [Fact]
    public void Consulta_fica_nos_donos_da_lista_e_separa_issue_de_pr()
    {
        Assert.Equal("TDBISAMQuery user:bmsoft user:GFBmsoft",
            GitHubService.MontarConsulta("  TDBISAMQuery ", TipoDeBusca.Codigo, Donos));
        Assert.Equal("boleto user:bmsoft user:GFBmsoft is:issue",
            GitHubService.MontarConsulta("boleto", TipoDeBusca.Issues, Donos));
        Assert.Equal("boleto user:bmsoft user:GFBmsoft is:pr",
            GitHubService.MontarConsulta("boleto", TipoDeBusca.PullRequests, Donos));

        // dono repetido (dois repositórios da mesma org) entra uma vez só
        Assert.Equal("x user:bmsoft", GitHubService.MontarConsulta("x", TipoDeBusca.Commits, new[] { "bmsoft", "BMSoft" }));
    }

    [Fact]
    public void Consulta_que_ja_diz_onde_procurar_nao_ganha_os_donos()
    {
        Assert.Equal("juros repo:bmsoft/Financeiro",
            GitHubService.MontarConsulta("juros repo:bmsoft/Financeiro", TipoDeBusca.Codigo, Donos));
        Assert.Equal("juros org:outra", GitHubService.MontarConsulta("juros org:outra", TipoDeBusca.Commits, Donos));
        Assert.Equal("juros is:pr user:bmsoft user:GFBmsoft",
            GitHubService.MontarConsulta("juros is:pr", TipoDeBusca.PullRequests, Donos));
    }

    [Fact]
    public void Url_da_busca_no_site_tem_o_tipo_certo()
    {
        Assert.Equal("https://github.com/search?q=a%20user%3Ab&type=code",
            GitHubService.UrlDaBusca("a user:b", TipoDeBusca.Codigo));
        Assert.EndsWith("&type=pullrequests", GitHubService.UrlDaBusca("a", TipoDeBusca.PullRequests));
    }

    [Fact]
    public void Codigo_traz_o_arquivo_e_a_linha_que_casou()
    {
        const string json = """
        {
          "total_count": 101,
          "items": [
            {
              "name": "uLog.pas", "path": "src/Utils/uLog.pas",
              "html_url": "https://github.com/bmsoft/api/blob/abc/src/Utils/uLog.pas",
              "repository": { "full_name": "bmsoft/api" },
              "text_matches": [
                { "property": "content", "fragment": "uses\n  SysUtils,\n  DBISAMTb; // TDBISAMQuery\n\ntype",
                  "matches": [ { "text": "TDBISAMQuery", "indices": [26, 38] } ] }
              ]
            },
            { "path": "LEIAME.md", "repository": { "full_name": "bmsoft/api" } }
          ]
        }
        """;

        var pagina = GitHubService.LerBusca(json, TipoDeBusca.Codigo);

        Assert.Equal(101, pagina.Total);
        Assert.Equal("src/Utils/uLog.pas", pagina.Itens[0].Titulo);
        Assert.Equal("bmsoft/api", pagina.Itens[0].Repo);
        Assert.Equal("DBISAMTb; // TDBISAMQuery", pagina.Itens[0].Trecho);
        Assert.Equal("", pagina.Itens[1].Trecho);
    }

    [Fact]
    public void Commit_traz_a_primeira_linha_o_hash_curto_e_o_autor()
    {
        const string json = """
        {
          "total_count": 2,
          "items": [
            {
              "sha": "97703abeb1a37cd2b2e84658f7620961ac087244",
              "html_url": "https://github.com/bmsoft/Financeiro/commit/97703ab",
              "commit": { "message": "Boleto online\n\nDetalhes do pedido", "author": { "name": "Gabriel", "date": "2026-11-30T12:00:00Z" } },
              "author": { "login": "GFBmsoft" },
              "repository": { "full_name": "bmsoft/Financeiro" }
            },
            {
              "sha": "fe83585df68c0978b9ff4a2ef2db86f24814be53",
              "commit": { "message": "Remessa", "author": { "name": "Colega sem conta", "date": "2026-11-01T12:00:00Z" } },
              "author": null,
              "repository": { "full_name": "bmsoft/Financeiro" }
            }
          ]
        }
        """;

        var itens = GitHubService.LerBusca(json, TipoDeBusca.Commits).Itens;

        Assert.Equal("Boleto online", itens[0].Titulo);
        Assert.Equal("97703ab", itens[0].Referencia);
        Assert.Equal("GFBmsoft", itens[0].Autor);
        Assert.Equal(new DateTime(2026, 11, 30, 12, 0, 0), itens[0].Quando);
        Assert.Equal("Colega sem conta", itens[1].Autor);
    }

    [Fact]
    public void Issue_e_pr_trazem_o_estado_como_no_github()
    {
        static string Item(int n, string estado, string extra = "") => $$"""
            { "number": {{n}}, "title": "T{{n}}", "state": "{{estado}}", "html_url": "u{{n}}",
              "repository_url": "https://api.github.com/repos/bmsoft/Notas", "user": { "login": "colega" },
              "updated_at": "2026-12-01T10:00:00Z" {{extra}} }
            """;
        var json = $$"""
            { "total_count": 6, "items": [
              {{Item(1, "open")}},
              {{Item(2, "closed")}},
              {{Item(3, "open", ", \"draft\": false, \"pull_request\": { \"merged_at\": null }")}},
              {{Item(4, "open", ", \"draft\": true, \"pull_request\": { \"merged_at\": null }")}},
              {{Item(5, "closed", ", \"pull_request\": { \"merged_at\": \"2026-12-01T09:00:00Z\" }")}},
              {{Item(6, "closed", ", \"pull_request\": { \"merged_at\": null }")}}
            ] }
            """;

        var itens = GitHubService.LerBusca(json, TipoDeBusca.Issues).Itens;

        Assert.Equal(new[] { "aberta", "fechada", "aberto", "rascunho", "mesclado", "fechado" }, itens.Select(i => i.Estado));
        Assert.Equal("bmsoft/Notas", itens[0].Repo);
        Assert.Equal("#1", itens[0].Referencia);
        Assert.Equal("colega", itens[0].Autor);
    }

    [Fact]
    public void Recusa_explica_a_cota_e_repassa_o_motivo_do_github()
    {
        Assert.Contains("por minuto", GitHubService.MotivoDaBuscaRecusada(403, "{\"message\":\"API rate limit exceeded\"}"));
        Assert.Contains("por minuto", GitHubService.MotivoDaBuscaRecusada(429, ""));
        Assert.Equal("The search is longer than 256 characters.", GitHubService.MotivoDaBuscaRecusada(422,
            "{\"message\":\"Validation Failed\",\"errors\":[{\"message\":\"The search is longer than 256 characters.\"}]}"));
        Assert.Contains("não existe no GitHub", GitHubService.MotivoDaBuscaRecusada(422,
            "{\"errors\":[{\"message\":\"The listed users and repositories cannot be searched either because the resources do not exist or you do not have permission to view them.\"}]}"));
    }

    // ------------------------------------------------------------- a janela

    private static IReadOnlyDictionary<string, string> Lista() =>
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { ["bmsoft/Financeiro"] = "id-fin" };

    private static PaginaDaBusca Pagina(int total, params string[] repos) =>
        new(total, repos.Select((r, i) => new ResultadoDaBusca { Repo = r, Titulo = $"arquivo{i}.pas" }).ToList());

    [Fact]
    public async Task Busca_nos_donos_da_lista_e_marca_o_que_esta_nela()
    {
        string? enviada = null;
        var vm = new BuscaViewModel("GFBmsoft", Task.FromResult(Lista()))
        {
            Consultar = (q, _) => { enviada = q; return Task.FromResult(Pagina(120, "BMSoft/financeiro", "outra/coisa")); },
        };
        await vm.CarregarAsync();
        Assert.Contains("bmsoft", vm.Subtitulo);

        vm.Texto = "juros";
        await vm.BuscarCommand.ExecuteAsync(null);

        Assert.Equal("juros user:bmsoft", enviada);
        Assert.Equal(2, vm.Resultados.Count);
        Assert.Equal("id-fin", vm.Resultados[0].RepoId);
        Assert.False(vm.Resultados[1].NaLista);
        Assert.True(vm.TemMais);
        Assert.Equal("120 resultados; aqui os 2 primeiros.", vm.Resumo);

        // o primeiro vem escolhido; "Ir para o repositório" leva a ele e fecha a janela
        var fechou = false;
        vm.Fechar += () => fechou = true;
        Assert.True(vm.SelecionadoNaLista);
        vm.IrParaRepositorioCommand.Execute(null);
        Assert.Equal("id-fin", vm.Escolhido);
        Assert.True(fechou);
    }

    [Fact]
    public async Task Trocar_de_tipo_refaz_a_busca_e_a_resposta_atrasada_nao_vale()
    {
        var codigo = new TaskCompletionSource<PaginaDaBusca>();
        var vm = new BuscaViewModel("GFBmsoft", Task.FromResult(Lista()))
        {
            Consultar = (_, tipo) => tipo == TipoDeBusca.Codigo ? codigo.Task : Task.FromResult(Pagina(1, "bmsoft/Financeiro")),
        };
        await vm.CarregarAsync();
        vm.Texto = "juros";

        var primeira = vm.BuscarCommand.ExecuteAsync(null);
        await vm.MostrarCommand.ExecuteAsync(TipoDeBusca.Commits);
        codigo.SetResult(Pagina(50, "a/b", "c/d"));
        await primeira;

        Assert.True(vm.EmCommits);
        Assert.Single(vm.Resultados);
        Assert.False(vm.Buscando);
    }

    [Fact]
    public async Task Erro_aparece_e_sem_conta_nem_chega_a_buscar()
    {
        var vm = new BuscaViewModel("GFBmsoft", Task.FromResult(Lista()))
        {
            Consultar = (_, _) => throw new InvalidOperationException("Busca recusada: o token não foi aceito."),
        };
        await vm.CarregarAsync();
        vm.Texto = "x";
        await vm.BuscarCommand.ExecuteAsync(null);
        Assert.Equal("Busca recusada: o token não foi aceito.", vm.Erro);
        Assert.False(vm.Vazio);

        var chamou = false;
        var semConta = new BuscaViewModel("", Task.FromResult(Lista()))
        {
            Consultar = (_, _) => { chamou = true; return Task.FromResult(Pagina(0)); },
        };
        semConta.Texto = "x";
        await semConta.BuscarCommand.ExecuteAsync(null);
        Assert.False(chamou);
        Assert.Contains("Configurações → Contas", semConta.Erro);
    }

    [Fact]
    public async Task Sem_repositorio_no_github_a_busca_vale_para_o_github_inteiro()
    {
        string? enviada = null;
        var vm = new BuscaViewModel("GFBmsoft", Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string>()))
        {
            Consultar = (q, _) => { enviada = q; return Task.FromResult(Pagina(0)); },
        };
        await vm.CarregarAsync();
        vm.Texto = "juros";
        await vm.BuscarCommand.ExecuteAsync(null);

        Assert.Equal("juros", enviada);
        Assert.Contains("GitHub inteiro", vm.Subtitulo);
        Assert.Equal("Nada encontrado.", vm.TextoVazio);
    }

    // ------------------------------------------------------ os repositórios da lista

    private sealed class FakeDialogs : IDialogService
    {
        public Task<bool> ConfirmAsync(string t, string m) => Task.FromResult(true);
        public Task<string?> PickFolderAsync(string t) => Task.FromResult<string?>(null);
        public Task<string?> PromptAsync(string t, string l, string i = "") => Task.FromResult<string?>(null);
        public Task<(string Nome, string Cor)?> ShowGroupAsync(string t, string n, string c) => Task.FromResult<(string, string)?>(null);
        public Task ShowAddRepoAsync(MainViewModel m) => Task.CompletedTask;
        public Task ShowRepoConfigAsync(MainViewModel m, Repo r) => Task.CompletedTask;
        public Task ShowSettingsAsync(MainViewModel m) => Task.CompletedTask;
        public Task ShowBranchesAsync(MainViewModel m, Repo r) => Task.CompletedTask;
        public Task ShowEsteiraAsync(string s, string b, string u, string n, int v) => Task.CompletedTask;
        public Task ShowNovidadesAsync() => Task.CompletedTask;
        public Task ShowStashAsync(MainViewModel m, Repo r) => Task.CompletedTask;
    }

    [Fact]
    public async Task Repositorios_da_lista_saem_do_origin_no_github()
    {
        var raiz = Path.Combine(Path.GetTempPath(), "grepos-busca-" + Path.GetRandomFileName());
        var noGitHub = Path.Combine(raiz, "fin");
        var local = Path.Combine(raiz, "local");
        var antes = Environment.GetEnvironmentVariable("GREPOS_HOME");
        Environment.SetEnvironmentVariable("GREPOS_HOME", Path.Combine(raiz, "home"));
        try
        {
            foreach (var d in new[] { noGitHub, local })
            {
                Directory.CreateDirectory(d);
                await GitService.RunAsync(d, new[] { "init", "-q" });
            }
            await GitService.RunAsync(noGitHub, new[] { "remote", "add", "origin", "https://GFBmsoft@github.com/bmsoft/Financeiro.git" });

            var main = new MainViewModel(new FakeDialogs());
            main.AddRepository(noGitHub, "Financeiro", null);
            main.AddRepository(local, "Local", null);

            var mapa = await main.ReposNoGitHubAsync();

            Assert.Equal("bmsoft/Financeiro", Assert.Single(mapa).Key);
            Assert.True(mapa.ContainsKey("BMSOFT/financeiro"));
            Assert.Contains(main.ItensDaPaleta(), i => i.Titulo == "Buscar no GitHub…");
        }
        finally
        {
            Environment.SetEnvironmentVariable("GREPOS_HOME", antes);
            try { Directory.Delete(raiz, true); } catch (Exception) { /* pasta temporária */ }
        }
    }
}
