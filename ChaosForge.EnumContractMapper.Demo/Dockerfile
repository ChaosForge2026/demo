FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy source generator project
COPY ChaosForge.EnumContractMapper/ChaosForge.EnumContractMapper.csproj ChaosForge.EnumContractMapper/
# Copy demo project
COPY demo/ChaosForge.EnumContractMapper.Demo/ChaosForge.EnumContractMapper.Demo.csproj demo/ChaosForge.EnumContractMapper.Demo/

RUN dotnet restore ChaosForge.EnumContractMapper/ChaosForge.EnumContractMapper.csproj && \
    dotnet restore demo/ChaosForge.EnumContractMapper.Demo/ChaosForge.EnumContractMapper.Demo.csproj

COPY README.md README.md
COPY ChaosForge.EnumContractMapper/ ChaosForge.EnumContractMapper/
COPY demo/ChaosForge.EnumContractMapper.Demo/ demo/ChaosForge.EnumContractMapper.Demo/

RUN dotnet publish demo/ChaosForge.EnumContractMapper.Demo/ChaosForge.EnumContractMapper.Demo.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "ChaosForge.EnumContractMapper.Demo.dll"]
