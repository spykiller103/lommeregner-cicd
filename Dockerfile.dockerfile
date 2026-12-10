# ==================================================================
# Dockerfile for Lommeregner - multi-stage build
#
# Stage 1 ("build") bruger det store SDK-image til at compile koden.
# Stage 2 ("final") bruger det lille runtime-image og indeholder KUN
# det færdige program. Resultat: et mindre og mere sikkert image.
#
# Byg: docker build -t lommeregner .
# Kør: docker run --rm lommeregner 5 + 3
# ==================================================================
# ---------- Stage 1: byg ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# Kopiér først KUN projektfilen og gendan NuGet-pakker.
# Docker cacher hvert lag: så længe .csproj ikke ændres, genbruges
# restore-laget, og efterfølgende builds bliver hurtigere.
COPY src/Lommeregner/Lommeregner.csproj src/Lommeregner/
RUN dotnet restore src/Lommeregner/Lommeregner.csproj
# Kopiér resten af kildekoden og publicér en Release-version til /app
COPY src/ src/
RUN dotnet publish src/Lommeregner/Lommeregner.csproj \
 --configuration Release \
 --no-restore \
 --output /app
# ---------- Stage 2: kør ----------
# runtime-imaget indeholder kun det, der skal til for at KØRE .NET-programmer
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app
# Hent kun det publicerede resultat fra build-stagen
COPY --from=build /app .
# Kør som almindelig bruger (ikke root). APP_UID er defineret i Microsofts images.
USER $APP_UID
# ENTRYPOINT = kommandoen der køres når containeren starter.
# Argumenter efter image-navnet (fx "5 + 3") sendes videre til programmet.
ENTRYPOINT ["dotnet", "Lommeregner.dll"]