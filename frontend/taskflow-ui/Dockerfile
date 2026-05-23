FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["TaskFlowPro.API.csproj", "."]
RUN dotnet restore "./TaskFlowPro.API.csproj"
COPY . .
RUN dotnet build "TaskFlowPro.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TaskFlowPro.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TaskFlowPro.API.dll"]