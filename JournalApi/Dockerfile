# Сборка
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Копируем проект и восстанавливаем зависимости
COPY ["JournalApi.csproj", "./"]
RUN dotnet restore "JournalApi.csproj"

# Копируем всё остальное и компилируем
COPY . .
RUN dotnet publish "JournalApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Финальный образ
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish .

# Прокидываем порт
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "JournalApi.dll"]