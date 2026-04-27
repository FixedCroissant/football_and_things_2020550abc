#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

#PUBLISH TO APP TO DOCKER CONTAINER
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build-env
WORKDIR /app

# Copy csproj and restore as distinct layers
COPY *.csproj ./
RUN dotnet restore

# Copy everything else and build
COPY . .
RUN dotnet publish -c Release -o out

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app
COPY --from=build-env /app/out .

#ADJUST PORTS
# Expose the port in the container
EXPOSE 80/tcp

ENV PORT 80

# ADD VARIABLES
ENV ASPNETCORE_URLS=""
ENV SERVER_PORT 4000
ENV DATABASE yourdatabase
ENV DB_PORT 1234
ENV DATABASE_HOST localhost
ENV DATABASE_USERNAME this_might_need_to_be_changed
ENV DATABASE_PASSWORD need_to_change_this
ENV ASPNETCORE_ENVIRONMENT Development

#TAG INFORMATION
#ARG GIT_COMMIT=unspecified
#LABEL git_commit=$GIT_COMMIT

#ARG VERSION



##EXAMPLE
#docker build -t flask-local-build --build-arg GIT_COMMIT=$(git log -1 --format=%h) .
#EXAMPLE TO TAG WITH SHA
#$ docker build -t footballwebapi:$(git log -1 --format=%h) . 
#OTHER OPTIONS WOULD BE TO TAG BASED ON DATE
##END EXAMPLE



# Run the app on container startup
# Use your project name for the second parameter
# e.g. FootballWebAPI.dll
ENTRYPOINT [ "dotnet", "FootballWebAPI.dll"]