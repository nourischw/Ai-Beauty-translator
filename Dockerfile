FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["src/AiBeautyTranslator/AiBeautyTranslator.csproj", "src/AiBeautyTranslator/"]
RUN dotnet restore "src/AiBeautyTranslator/AiBeautyTranslator.csproj"
COPY . .
WORKDIR "/src/src/AiBeautyTranslator"
RUN dotnet build "AiBeautyTranslator.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "AiBeautyTranslator.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AiBeautyTranslator.dll"]
