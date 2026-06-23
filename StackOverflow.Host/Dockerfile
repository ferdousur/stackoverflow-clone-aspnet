# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy csproj files first (layer caching er jonno)
COPY ["StackOverflow.Host/StackOverflow.Host.csproj", "StackOverflow.Host/"]
COPY ["StackOverflow.Application/StackOverflow.Application.csproj", "StackOverflow.Application/"]
COPY ["StackOverflow.Domain/StackOverflow.Domain.csproj", "StackOverflow.Domain/"]
COPY ["StackOverflow.Infrastructure/StackOverflow.Infrastructure.csproj", "StackOverflow.Infrastructure/"]

RUN dotnet restore "StackOverflow.Host/StackOverflow.Host.csproj"

# Copy everything else
COPY . .

WORKDIR /src/StackOverflow.Host
RUN dotnet build "StackOverflow.Host.csproj" -c Release -o /app/build

# Stage 2: Publish
FROM build AS publish
RUN dotnet publish "StackOverflow.Host.csproj" -c Release -o /app/publish

# Stage 3: Runtime (choto image, shudhu runtime, SDK na)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "StackOverflow.Host.dll"]
