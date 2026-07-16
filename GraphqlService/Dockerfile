# ============================================================================
# ESTÁGIO 1: BUILD
# ============================================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# ----------------------------------------------------------------------------
# Copia os .csproj de TODOS os projetos envolvidos na cadeia de referências:
# GraphqlService -> AppService -> Service -> Repository
#
# É preciso copiar os 4, na mesma estrutura de pastas que eles têm na
# solution, ANTES do restore. Se faltar um, o "dotnet restore" abaixo falha
# dizendo que não encontrou o projeto referenciado.
# ----------------------------------------------------------------------------
COPY ["GraphqlService/GraphqlService.csproj", "GraphqlService/"]
COPY ["AppService/AppService.csproj", "AppService/"]
COPY ["Service/Service.csproj", "Service/"]
COPY ["Repository/Repository.csproj", "Repository/"]

# Restaura os pacotes NuGet do GraphqlService — como ele referencia os
# outros 3 projetos, o restore resolve a cadeia inteira de uma vez.
RUN dotnet restore "GraphqlService/GraphqlService.csproj"

# Copia o código-fonte completo (agora sim, todos os .cs de todos os
# projetos da solution, já que o contexto de build é a raiz).
COPY . .

WORKDIR /src/GraphqlService
RUN dotnet publish -c Release -o /app/publish


# ============================================================================
# ESTÁGIO 2: RUNTIME
# ============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

# ----------------------------------------------------------------------------
# Esta variável sobrescreve, dentro do container, a URL que o Mutation.cs
# usa para chamar a Integração (lembra do builder.Configuration["Integracao:BaseUrl"]
# no Program.cs?). Aqui ainda deixamos um valor de fallback para teste local
# isolado; quando juntarmos no docker-compose, vamos sobrescrever de novo
# apontando para o nome do serviço (ex: http://integracao:8080).
# ----------------------------------------------------------------------------
ENV Integracao__BaseUrl=http://localhost:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "GraphqlService.dll"]