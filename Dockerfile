# Etapa 1: Compilación (Build)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiamos todo el contenido de la carpeta actual al contenedor
COPY . .

# Compilamos el proyecto WebAPI
RUN dotnet restore "src/DentalRecall.WebAPI/DentalRecall.WebAPI.csproj"
RUN dotnet publish "src/DentalRecall.WebAPI/DentalRecall.WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Etapa 2: Ejecución (Runtime)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Configurar el puerto por defecto de .NET 10 en contenedores
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "DentalRecall.WebAPI.dll"]