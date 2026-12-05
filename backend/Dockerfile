FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY src/Stashly.Core/Stashly.Core.csproj src/Stashly.Core/
COPY src/Stashly.Infrastructure/Stashly.Infrastructure.csproj src/Stashly.Infrastructure/
COPY src/Stashly.Api/Stashly.Api.csproj src/Stashly.Api/
RUN dotnet restore src/Stashly.Api/Stashly.Api.csproj
COPY src/ src/
RUN dotnet publish src/Stashly.Api/Stashly.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Stashly.Api.dll"]
