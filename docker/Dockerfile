# Fast Multi-Arch .NET 10 Dockerfile (runs SDK natively on $BUILDPLATFORM — zero QEMU slowdown!)
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src

COPY TheHut.slnx ./
COPY src/TheHut.Shared/TheHut.Shared.csproj src/TheHut.Shared/
COPY src/TheHut.UI/TheHut.UI.csproj src/TheHut.UI/
COPY src/TheHut.Client/TheHut.Client.csproj src/TheHut.Client/
COPY src/TheHut.Server/TheHut.Server.csproj src/TheHut.Server/

RUN dotnet restore src/TheHut.Server/TheHut.Server.csproj -a $TARGETARCH

COPY src/TheHut.Shared/ src/TheHut.Shared/
COPY src/TheHut.UI/ src/TheHut.UI/
COPY src/TheHut.Client/ src/TheHut.Client/
COPY src/TheHut.Server/ src/TheHut.Server/

RUN dotnet publish src/TheHut.Server/TheHut.Server.csproj -c Release -a $TARGETARCH -o /app/publish --no-restore && \
    dotnet publish src/TheHut.Client/TheHut.Client.csproj -c Release -o /app/client-publish && \
    rm -rf /app/publish/wwwroot && \
    cp -R /app/client-publish/wwwroot /app/publish/wwwroot

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENV THEHUT_DATA_DIR=/data
VOLUME ["/data"]
EXPOSE 8080

ENTRYPOINT ["dotnet", "TheHut.Server.dll"]
