# ============================================================================
# ESTÁGIO 1: BUILD
# ============================================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Repara no caminho: a pasta do projeto Blazor tem o MESMO nome da solution
# (TesteDockerQA/TesteDockerQA.csproj), por isso repetimos a pasta duas vezes.
COPY ["TesteDockerQA/TesteDockerQA.csproj", "TesteDockerQA/"]
RUN dotnet restore "TesteDockerQA/TesteDockerQA.csproj"

COPY . .
WORKDIR /src/TesteDockerQA
RUN dotnet publish -c Release -o /app/publish


# ============================================================================
# ESTÁGIO 2: RUNTIME
# ============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

# Sobrescreve, dentro do container, para onde o Blazor aponta o GraphqlService
# (mesmo princípio do Integracao__BaseUrl acima). Valor de fallback aqui;
# no docker-compose vamos trocar para http://graphql-service:8080.
ENV GraphqlService__BaseUrl=http://localhost:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "TesteDockerQA.dll"]