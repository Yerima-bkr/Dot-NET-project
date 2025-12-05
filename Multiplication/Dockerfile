FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /yerima
COPY . .
RUN dotnet publish -c Release -o sortie

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /yerima
COPY --from=build /yerima/sortie .
CMD ["dotnet", "Multiplication.dll"]
