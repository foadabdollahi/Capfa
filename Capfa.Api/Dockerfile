FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Capfa/Capfa.csproj", "Capfa/"]
COPY ["Capfa.Api/Capfa.Api.csproj", "Capfa.Api/"]
RUN dotnet restore "Capfa.Api/Capfa.Api.csproj"
COPY Capfa/ Capfa/
COPY Capfa.Api/ Capfa.Api/
RUN dotnet publish "Capfa.Api/Capfa.Api.csproj" -c Release --no-restore -o /app/publish /p:UseAppHost=false

FROM build AS test
COPY ["Capfa.Tests/", "Capfa.Tests/"]
RUN dotnet test "Capfa.Tests/Capfa.Tests.csproj" -c Release

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "Capfa.Api.dll"]
