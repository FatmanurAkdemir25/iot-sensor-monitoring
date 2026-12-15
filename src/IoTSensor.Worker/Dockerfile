FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["global.json", "./"]
COPY ["src/IoTSensor.Domain/IoTSensor.Domain.csproj", "src/IoTSensor.Domain/"]
COPY ["src/IoTSensor.Application/IoTSensor.Application.csproj", "src/IoTSensor.Application/"]
COPY ["src/IoTSensor.Infrastructure/IoTSensor.Infrastructure.csproj", "src/IoTSensor.Infrastructure/"]
COPY ["src/IoTSensor.Worker/IoTSensor.Worker.csproj", "src/IoTSensor.Worker/"]

RUN dotnet restore "src/IoTSensor.Worker/IoTSensor.Worker.csproj"

COPY src/ src/

RUN dotnet publish "src/IoTSensor.Worker/IoTSensor.Worker.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "IoTSensor.Worker.dll"]
