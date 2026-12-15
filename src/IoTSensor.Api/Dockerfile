FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["global.json", "./"]
COPY ["src/IoTSensor.Domain/IoTSensor.Domain.csproj", "src/IoTSensor.Domain/"]
COPY ["src/IoTSensor.Application/IoTSensor.Application.csproj", "src/IoTSensor.Application/"]
COPY ["src/IoTSensor.Infrastructure/IoTSensor.Infrastructure.csproj", "src/IoTSensor.Infrastructure/"]
COPY ["src/IoTSensor.Api/IoTSensor.Api.csproj", "src/IoTSensor.Api/"]

RUN dotnet restore "src/IoTSensor.Api/IoTSensor.Api.csproj"

COPY src/ src/

RUN dotnet publish "src/IoTSensor.Api/IoTSensor.Api.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "IoTSensor.Api.dll"]
