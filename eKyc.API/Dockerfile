#FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
#WORKDIR /app
#
#EXPOSE 8080
#EXPOSE 8081
#
#FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
#WORKDIR /src
#
#COPY . .
#
#RUN dotnet restore "eKyc.API.csproj"
#
#RUN dotnet publish "eKyc.API.csproj" \
    #-c Release \
    #-o /app/publish
#
#FROM base AS final
#WORKDIR /app
#
#COPY --from=build /app/publish .
#
#ENTRYPOINT ["dotnet", "eKyc.API.dll"]

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Data/Data.csproj Data/
COPY eKyc.API/eKyc.API.csproj eKyc.API/

RUN dotnet restore "eKyc.API/eKyc.API.csproj"

COPY Data/ Data/
COPY eKyc.API/ eKyc.API/

WORKDIR /src/eKyc.API
RUN dotnet publish "eKyc.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "eKyc.API.dll"]