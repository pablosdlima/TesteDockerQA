using Repository;

namespace Service;

public interface IHelloDomainService
{
    Task<string> ObterSaudacaoAsync();
}

public class HelloDomainService : IHelloDomainService
{
    private readonly IHelloRepository _repository;

    public HelloDomainService(IHelloRepository repository)
    {
        _repository = repository;
    }

    public async Task<string> ObterSaudacaoAsync()
    {
        var saudacao = await _repository.ObterSaudacaoAsync();
        return $"{saudacao} -> passou pelo Service";
    }
}