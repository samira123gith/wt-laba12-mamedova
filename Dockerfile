FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Копируем правильный файл проекта
COPY ["wt_lab8_8razor_postgresql_mamedova.csproj", "./"]
RUN dotnet restore "./wt_lab8_8razor_postgresql_mamedova.csproj"

COPY . .
RUN dotnet publish "./wt_lab8_8razor_postgresql_mamedova.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# ВОТ ЗДЕСЬ МЕНЯЕМ ИМЯ НА ПРАВИЛЬНОЕ:
ENTRYPOINT ["dotnet", "wt_lab8_8razor_postgresql_mamedova.dll"]