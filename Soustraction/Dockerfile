FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /yeye
COPY . .
RUN dotnet publish -c Release -o sortie

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /yeye
COPY --from=build /yeye/sortie .
CMD ["dotnet", "Soustraction.dll"]
