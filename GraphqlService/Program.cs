using AppService;
using Service;
using Repository;
using GraphqlService;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IHelloRepository, HelloRepository>();
builder.Services.AddScoped<IHelloDomainService, HelloDomainService>();
builder.Services.AddScoped<IHelloAppService, HelloAppService>();

builder.Services.AddHttpClient("Integracao", client =>
{
    var baseUrl = builder.Configuration["Integracao:BaseUrl"] ?? "http://localhost:5050";
    client.BaseAddress = new Uri(baseUrl);
});

builder.Services
    .AddGraphQLServer()
    .AddQueryType<Query>()
    .AddMutationType<Mutation>();

var app = builder.Build();

app.MapGraphQL(); // endpoint fica em /graphql

app.Run();