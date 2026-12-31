FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
ENV ASPNETCORE_FORWARDEDHEADERS_ENABLED=true
COPY --from=build /app .
ENTRYPOINT ["dotnet", "UsersApp.dll"]
