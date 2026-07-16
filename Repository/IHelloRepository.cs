namespace Repository;

public interface IHelloRepository
{
    Task<string> ObterSaudacaoAsync();
}

public class HelloRepository : IHelloRepository
{
    public Task<string> ObterSaudacaoAsync()
    {
        return Task.FromResult("Hello World do Repository");
    }
}