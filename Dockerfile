# Stage 1: Build React frontend
FROM node:22-alpine AS web-build
WORKDIR /web
COPY ClientApp/package.json ClientApp/package-lock.json ./
RUN npm ci
COPY ClientApp/ ./
RUN npm run build

# Stage 2: Build & publish .NET 10 API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS api-build
WORKDIR /src
COPY Directory.Build.props Uni.slnx ./
COPY Uni.Domain/Uni.Domain.csproj Uni.Domain/
COPY Uni.Application/Uni.Application.csproj Uni.Application/
COPY Uni.Infrastructure/Uni.Infrastructure.csproj Uni.Infrastructure/
COPY Uni.Api/Uni.Api.csproj Uni.Api/
RUN dotnet restore Uni.Api/Uni.Api.csproj

COPY Uni.Domain/ Uni.Domain/
COPY Uni.Application/ Uni.Application/
COPY Uni.Infrastructure/ Uni.Infrastructure/
COPY Uni.Api/ Uni.Api/
RUN dotnet publish Uni.Api/Uni.Api.csproj -c Release -o /app/publish --no-restore

# Stage 3: Runtime (API + compiled React SPA in wwwroot)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=api-build /app/publish ./
COPY --from=web-build /web/dist ./wwwroot

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
CMD ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} exec dotnet Uni.Api.dll"]
