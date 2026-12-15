# Fase 1: applicatie bouwen
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
 
WORKDIR /src
 
# Eerst projectbestand kopiëren
COPY PortfolioApi.csproj ./
 
# NuGet-pakketten herstellen
RUN dotnet restore PortfolioApi.csproj
 
# Overige backendbestanden kopiëren
COPY . ./
 
# Applicatie publiceren
RUN dotnet publish PortfolioApi.csproj \
    -c Release \
    -o /app/publish \
    --no-restore
 
 
# Fase 2: applicatie uitvoeren
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
 
WORKDIR /app
 
# De API luistert binnen Docker op poort 8080
ENV ASPNETCORE_URLS=http://+:8080
 
EXPOSE 8080
 
# Alleen de gepubliceerde bestanden kopiëren
COPY --from=build /app/publish ./
 
# De applicatie starten
ENTRYPOINT ["dotnet", "PortfolioApi.dll"]