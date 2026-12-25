FROM mcr.microsoft.com/dotnet/sdk:11.0-preview AS build
WORKDIR /src
COPY YearProgressBar.csproj .
RUN dotnet restore
COPY Program.cs .
RUN dotnet publish -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/runtime:11.0-preview
WORKDIR /workspace
COPY --from=build /app/publish /app/publish
ENTRYPOINT ["dotnet", "/app/publish/YearProgressBar.dll"]
