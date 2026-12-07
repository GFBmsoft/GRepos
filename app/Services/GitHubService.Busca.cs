using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;

namespace GRepos.Services;

/// <summary>O que a busca procura, como os subcomandos do "gh search".</summary>
public enum TipoDeBusca { Codigo, Commits, Issues, PullRequests }

/// <summary>Uma linha do resultado da busca: arquivo, commit, issue ou PR.</summary>
public sealed class ResultadoDaBusca
{
    /// <summary>"dono/repositório".</summary>
    public string Repo { get; init; } = "";

    /// <summary>O caminho do arquivo, a primeira linha do commit ou o título da issue.</summary>
    public string Titulo { get; init; } = "";

    /// <summary>"#12" na issue e no PR, o hash curto no commit; vazio no código.</summary>
    public string Referencia { get; init; } = "";

    public string Autor { get; init; } = "";

    /// <summary>Só issue e PR: "aberta", "fechada", "rascunho", "mesclado"...</summary>
    public string Estado { get; init; } = "";

    /// <summary>Só código: a linha em que a busca casou.</summary>
    public string Trecho { get; init; } = "";

    public string Url { get; init; } = "";
    public DateTime? Quando { get; init; }
}

public sealed record PaginaDaBusca(int Total, IReadOnlyList<ResultadoDaBusca> Itens);

/// <summary>
/// O "gh search": código, commits, issues e PRs de vários repositórios numa consulta só.
/// A busca é a do GitHub, então só vê o que está lá: o código, da branch padrão de cada um.
/// </summary>
public static partial class GitHubService
{
    public const int ResultadosPorBusca = 50;

    private static readonly string[] Onde = { "repo:", "user:", "org:" };
    private static readonly string[] QualIssue = { "is:issue", "is:pr", "type:issue", "type:pr" };

    /// <summary>
    /// A consulta que vai ao GitHub: o texto digitado preso aos donos dos repositórios da
    /// lista, a não ser que ele já diga onde procurar (repo:, user:, org:). Issue e PR saem
    /// do mesmo endpoint: o is: é que separa um do outro.
    /// </summary>
    public static string MontarConsulta(string texto, TipoDeBusca tipo, IEnumerable<string> donos)
    {
        var termos = texto.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        bool Tem(string[] prefixos) =>
            termos.Any(t => prefixos.Any(p => t.StartsWith(p, StringComparison.OrdinalIgnoreCase)));

        var partes = termos.ToList();
        if (!Tem(Onde))
            partes.AddRange(donos.Distinct(StringComparer.OrdinalIgnoreCase).Select(d => "user:" + d));
        if (tipo is TipoDeBusca.Issues or TipoDeBusca.PullRequests && !Tem(QualIssue))
            partes.Add(tipo == TipoDeBusca.Issues ? "is:issue" : "is:pr");
        return string.Join(' ', partes);
    }

    /// <summary>A mesma busca na página do GitHub, para ver além dos primeiros resultados.</summary>
    public static string UrlDaBusca(string consulta, TipoDeBusca tipo) =>
        $"https://github.com/search?q={Uri.EscapeDataString(consulta)}&type=" + tipo switch
        {
            TipoDeBusca.Codigo => "code",
            TipoDeBusca.Commits => "commits",
            TipoDeBusca.Issues => "issues",
            _ => "pullrequests",
        };

    public static async Task<PaginaDaBusca> BuscarNoGitHubAsync(string consulta, TipoDeBusca tipo, string usuario)
    {
        // a busca de código não aceita chamada anônima, e a das outras sem token não vê os privados
        var token = await TokenAsync(usuario);
        if (string.IsNullOrEmpty(token)) throw new InvalidOperationException(SemToken(usuario));

        var endpoint = tipo switch { TipoDeBusca.Codigo => "code", TipoDeBusca.Commits => "commits", _ => "issues" };
        using var req = new HttpRequestMessage(HttpMethod.Get,
            $"https://api.github.com/search/{endpoint}?q={Uri.EscapeDataString(consulta)}&per_page={ResultadosPorBusca}");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        // o text-match traz o trecho em que a busca casou, além do arquivo
        req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/vnd.github.text-match+json"));

        using var resp = await Http.SendAsync(req);
        var json = await resp.Content.ReadAsStringAsync();
        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException("Busca recusada: " + MotivoDaBuscaRecusada((int)resp.StatusCode, json));
        return LerBusca(json, tipo);
    }

    /// <summary>
    /// Na busca, 403 e 429 são a cota: 30 buscas por minuto, e só 10 na de código. O 422 traz
    /// o motivo no corpo (texto longo demais, dono que o token não enxerga).
    /// </summary>
    public static string MotivoDaBuscaRecusada(int codigo, string json)
    {
        if (codigo is 403 or 429)
            return "o GitHub limita as buscas por minuto (as de código, a 10). Espere um minuto e busque de novo.";

        var motivo = MotivoDaRecusa(codigo, json);
        return motivo.Contains("cannot be searched", StringComparison.OrdinalIgnoreCase)
            ? "algum dono da busca (user:, org: ou repo:) não existe no GitHub, ou o token não enxerga ele."
            : motivo;
    }

    public static PaginaDaBusca LerBusca(string json, TipoDeBusca tipo)
    {
        using var doc = JsonDocument.Parse(json);
        var raiz = doc.RootElement;
        if (!raiz.TryGetProperty("items", out var itens) || itens.ValueKind != JsonValueKind.Array)
            return new PaginaDaBusca(0, Array.Empty<ResultadoDaBusca>());

        var lidos = itens.EnumerateArray().Select(i => tipo switch
        {
            TipoDeBusca.Codigo => LerCodigo(i),
            TipoDeBusca.Commits => LerCommitDaBusca(i),
            _ => LerIssueDaBusca(i),
        }).ToList();
        return new PaginaDaBusca(Inteiro(raiz, "total_count"), lidos);
    }

    private static ResultadoDaBusca LerCodigo(JsonElement i) => new()
    {
        Repo = NomeDoRepo(i),
        Titulo = Texto(i, "path"),
        Trecho = LinhaQueCasou(i),
        Url = Texto(i, "html_url"),
    };

    private static ResultadoDaBusca LerCommitDaBusca(JsonElement i)
    {
        var commit = i.TryGetProperty("commit", out var c) && c.ValueKind == JsonValueKind.Object ? c : default;
        var autor = commit.ValueKind == JsonValueKind.Object && commit.TryGetProperty("author", out var a) &&
                    a.ValueKind == JsonValueKind.Object ? a : default;
        var sha = Texto(i, "sha");
        var mensagem = commit.ValueKind == JsonValueKind.Object ? Texto(commit, "message") : "";
        var login = Login(i, "author");

        return new ResultadoDaBusca
        {
            Repo = NomeDoRepo(i),
            Titulo = mensagem.Split('\n')[0].Trim(),
            Referencia = sha.Length > 7 ? sha[..7] : sha,
            // commit de e-mail sem conta no GitHub vem sem login: vale o nome do git
            Autor = login.Length > 0 ? login : autor.ValueKind == JsonValueKind.Object ? Texto(autor, "name") : "",
            Url = Texto(i, "html_url"),
            Quando = autor.ValueKind == JsonValueKind.Object ? Data(autor, "date") : null,
        };
    }

    private static ResultadoDaBusca LerIssueDaBusca(JsonElement i)
    {
        const string prefixo = "https://api.github.com/repos/";
        var repo = Texto(i, "repository_url");
        var ehPr = i.TryGetProperty("pull_request", out var pr) && pr.ValueKind == JsonValueKind.Object;
        var aberta = Texto(i, "state") == "open";
        var rascunho = i.TryGetProperty("draft", out var d) && d.ValueKind == JsonValueKind.True;

        return new ResultadoDaBusca
        {
            Repo = repo.StartsWith(prefixo, StringComparison.OrdinalIgnoreCase) ? repo[prefixo.Length..] : repo,
            Titulo = Texto(i, "title"),
            Referencia = "#" + Inteiro(i, "number"),
            Autor = Login(i),
            Estado = !ehPr ? (aberta ? "aberta" : "fechada")
                : aberta ? (rascunho ? "rascunho" : "aberto")
                : Data(pr, "merged_at") is not null ? "mesclado" : "fechado",
            Url = Texto(i, "html_url"),
            Quando = Data(i, "updated_at"),
        };
    }

    private static string NomeDoRepo(JsonElement i) =>
        i.TryGetProperty("repository", out var r) && r.ValueKind == JsonValueKind.Object ? Texto(r, "full_name") : "";

    /// <summary>
    /// O trecho do text-match tem várias linhas em volta: fica a que contém o que casou, que
    /// é o que importa numa lista de dezenas de arquivos.
    /// </summary>
    private static string LinhaQueCasou(JsonElement i)
    {
        if (!i.TryGetProperty("text_matches", out var trechos) || trechos.ValueKind != JsonValueKind.Array) return "";

        foreach (var t in trechos.EnumerateArray())
        {
            var linhas = Texto(t, "fragment").Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
            if (linhas.Count == 0) continue;

            var casou = t.TryGetProperty("matches", out var m) && m.ValueKind == JsonValueKind.Array
                ? m.EnumerateArray().Select(x => Texto(x, "text")).FirstOrDefault(x => x.Length > 0) ?? ""
                : "";
            return linhas.FirstOrDefault(l => casou.Length > 0 && l.Contains(casou, StringComparison.OrdinalIgnoreCase))
                   ?? linhas[0];
        }
        return "";
    }
}
