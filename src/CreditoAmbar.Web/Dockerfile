FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

ENV NUGET_FALLBACK_PACKAGES=""

COPY NuGet.Config ./
COPY CreditoAmbar.slnx ./
COPY src/CreditoAmbar.Domain/CreditoAmbar.Domain.csproj src/CreditoAmbar.Domain/
COPY src/CreditoAmbar.Application/CreditoAmbar.Application.csproj src/CreditoAmbar.Application/
COPY src/CreditoAmbar.Infrastructure/CreditoAmbar.Infrastructure.csproj src/CreditoAmbar.Infrastructure/
COPY src/CreditoAmbar.Web/CreditoAmbar.Web.csproj src/CreditoAmbar.Web/

RUN dotnet restore src/CreditoAmbar.Web/CreditoAmbar.Web.csproj

COPY . .

RUN dotnet publish src/CreditoAmbar.Web/CreditoAmbar.Web.csproj \
    -c Release -o /app/publish

FROM nginx:alpine AS runtime
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
COPY src/CreditoAmbar.Web/nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 80