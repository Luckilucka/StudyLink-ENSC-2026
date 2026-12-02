# Étape 1 : Compilation et publication avec le SDK .NET 10
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish StudyLink.Api/StudyLink.Api.csproj -c Release -o /app/publish

# Étape 2 : Image d'exécution légère
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# Création du dossier pour la base SQLite persistante
RUN mkdir -p /app/data
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/studylink.db"
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "StudyLink.Api.dll"]