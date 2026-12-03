FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY Releases/Linux/wwwroot/* ./wwwroot/
COPY Releases/Linux/* ./
EXPOSE 5041
ENTRYPOINT ["./Backend"]