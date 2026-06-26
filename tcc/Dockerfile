FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY tcc.ServiceDefaults/ tcc.ServiceDefaults/
COPY tcc/ tcc/
WORKDIR /src/tcc
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
EXPOSE 8080
CMD ["sh", "-c", "dotnet tcc.dll --urls http://0.0.0.0:${PORT:-8080}"]
