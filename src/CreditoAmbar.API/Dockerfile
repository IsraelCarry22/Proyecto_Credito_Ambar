FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

ENV NUGET_FALLBACK_PACKAGES=""

COPY NuGet.Config ./
COPY CreditoAmbar.slnx ./
COPY src/CreditoAmbar.Domain/CreditoAmbar.Domain.csproj src/CreditoAmbar.Domain/
COPY src/CreditoAmbar.Application/CreditoAmbar.Application.csproj src/CreditoAmbar.Application/
COPY src/CreditoAmbar.Infrastructure/CreditoAmbar.Infrastructure.csproj src/CreditoAmbar.Infrastructure/
COPY src/CreditoAmbar.API/CreditoAmbar.API.csproj src/CreditoAmbar.API/

RUN dotnet restore src/CreditoAmbar.API/CreditoAmbar.API.csproj

COPY . .

RUN dotnet publish src/CreditoAmbar.API/CreditoAmbar.API.csproj \
    -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

RUN mkdir -p /app/wwwroot/uploads/clientes \
             /app/wwwroot/uploads/viviendas \
             /app/logs

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "CreditoAmbar.API.dll"]