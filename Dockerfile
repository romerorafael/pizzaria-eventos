FROM mcr.microsoft.com/dotnet/sdk:11.0 AS compilacao
ARG SERVICO
WORKDIR /codigo
COPY src/ src/
RUN dotnet publish src/$SERVICO -c Release -o /publicado

FROM mcr.microsoft.com/dotnet/aspnet:11.0
ARG SERVICO
ENV SERVICO=$SERVICO
WORKDIR /app
COPY --from=compilacao /publicado .
USER $APP_UID
ENTRYPOINT ["sh", "-c", "exec dotnet $SERVICO.dll"]