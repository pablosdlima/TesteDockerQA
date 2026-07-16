namespace Repository;

public class HelloRepository : IHelloRepository
{
    public Task<string> ObterSaudacaoAsync()
    {
        return Task.FromResult("Hello World do Repository");
    }
}
