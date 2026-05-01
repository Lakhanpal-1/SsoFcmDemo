FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY NuGet.Config ./
COPY SsoFcmDemo.slnx ./
COPY src/backend/SsoFcmDemo.API/SsoFcmDemo.API.csproj src/backend/SsoFcmDemo.API/
COPY src/backend/SsoFcmDemo.Application/SsoFcmDemo.Application.csproj src/backend/SsoFcmDemo.Application/
COPY src/backend/SsoFcmDemo.Contracts/SsoFcmDemo.Contracts.csproj src/backend/SsoFcmDemo.Contracts/
COPY src/backend/SsoFcmDemo.Domain/SsoFcmDemo.Domain.csproj src/backend/SsoFcmDemo.Domain/
COPY src/backend/SsoFcmDemo.Infrastructure/SsoFcmDemo.Infrastructure.csproj src/backend/SsoFcmDemo.Infrastructure/

RUN dotnet restore src/backend/SsoFcmDemo.API/SsoFcmDemo.API.csproj --configfile NuGet.Config

COPY src/backend src/backend
RUN dotnet publish src/backend/SsoFcmDemo.API/SsoFcmDemo.API.csproj --configuration Release --no-restore --output /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "SsoFcmDemo.API.dll"]
