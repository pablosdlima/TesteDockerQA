using System.Net.Http.Json;
using AppService;

namespace GraphqlService;

public class Mutation
{
    private readonly IHelloAppService _appService;
    private readonly IHttpClientFactory _httpClientFactory;

    public Mutation(IHelloAppService appService, IHttpClientFactory httpClientFactory)
    {
        _appService = appService;
        _httpClientFactory = httpClientFactory;
    }

    public async Task<string> ExecutarHello()
    {
        var saudacaoAppService = await _appService.ExecutarSaudacaoAsync();

        var integracaoClient = _httpClientFactory.CreateClient("Integracao");
        var respostaIntegracao = await integracaoClient.GetFromJsonAsync<RespostaIntegracao>("hello");

        return $"{saudacaoAppService} -> passou pela Mutation -> {respostaIntegracao?.Mensagem}";
    }
}

public record RespostaIntegracao(string Mensagem);