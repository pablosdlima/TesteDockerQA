# ============================================================================
# ESTÁGIO 1: BUILD
# ----------------------------------------------------------------------------
# Aqui usamos a imagem "sdk", que é pesada (tem compilador, MSBuild, etc.)
# mas só existe nesta etapa — ela não vai pra imagem final.
# ============================================================================
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

# Define a pasta de trabalho DENTRO do container para esta etapa.
# Tudo que rodarmos depois (RUN, COPY sem caminho absoluto) acontece aqui.
WORKDIR /src

# ----------------------------------------------------------------------------
# Copia SÓ o .csproj antes do resto do código.
# Por quê? O Docker cria uma "camada" (layer) de cache para cada instrução.
# Se só o código .cs mudar (e o .csproj não), o Docker reaproveita o cache
# do "dotnet restore" abaixo, em vez de baixar os pacotes NuGet de novo.
# Isso acelera MUITO os builds seguintes.
# ----------------------------------------------------------------------------
COPY ["Integracao/Integracao.csproj", "Integracao/"]

# Restaura os pacotes NuGet referenciados no .csproj (baixa as dependências).
RUN dotnet restore "Integracao/Integracao.csproj"

# Agora sim copia TODO o restante do código-fonte para dentro do container.
# Isso inclui a pasta Integracao inteira (código .cs, etc.)
# Nota: como o contexto de build é a raiz da solution, aqui também viriam
# as pastas de outros projetos (AppService, Service...) — sem problema,
# esse Dockerfile do Integracao simplesmente não vai usá-las.
COPY . .

# Muda a pasta de trabalho para dentro do projeto específico antes de publicar.
WORKDIR /src/Integracao

# "dotnet publish" compila o projeto em modo Release e gera os arquivos
# finais (DLLs, .dll de entrada, appsettings.json etc.) na pasta /app/publish.
RUN dotnet publish -c Release -o /app/publish


# ============================================================================
# ESTÁGIO 2: RUNTIME (imagem final que efetivamente vai rodar)
# ----------------------------------------------------------------------------
# Aqui trocamos para uma imagem BEM mais leve, que só tem o necessário para
# EXECUTAR uma aplicação ASP.NET Core — sem compilador, sem SDK completo.
# ============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime

WORKDIR /app

# Copia SOMENTE o resultado da publicação do estágio "build" anterior
# (a pasta /app/publish gerada lá em cima). Todo o resto do estágio de
# build (SDK, código-fonte, cache do NuGet) é descartado e não entra
# na imagem final — é isso que deixa a imagem final pequena.
COPY --from=build /app/publish .

# Define a porta interna que a aplicação vai escutar dentro do container.
# Isso sobrescreve a config de launchSettings.json (que é só para uso local
# no Visual Studio, não é usada dentro do container).
ENV ASPNETCORE_URLS=http://+:8080

# Apenas documentação/metadado: informa que o container expõe a porta 8080.
# Não abre a porta sozinho — isso quem faz é o "-p" do "docker run"
# ou o "ports:" do docker-compose.
EXPOSE 8080

# Comando executado quando o container inicia: roda a aplicação compilada.
ENTRYPOINT ["dotnet", "Integracao.dll"]