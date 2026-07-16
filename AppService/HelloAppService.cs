using Service;

namespace AppService;

public interface IHelloAppService
{
    Task<string> ExecutarSaudacaoAsync();
}

public class HelloAppService : IHelloAppService
{
    private readonly IHelloDomainService _service;

    public HelloAppService(IHelloDomainService service)
    {
        _service = service;
    }

    public async Task<string> ExecutarSaudacaoAsync()
    {
        var saudacao = await _service.ObterSaudacaoAsync();
        return $"{saudacao} -> passou pelo AppService";
    }
}