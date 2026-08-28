# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /app

# Copy solution and restore dependencies
COPY *.sln ./
COPY src/StoryMark.Platform/*.csproj src/StoryMark.Platform/
COPY src/StoryMark.Language/*.csproj src/StoryMark.Language/
RUN dotnet restore src/StoryMark.Platform/StoryMark.Platform.csproj

# Copy the rest of the source code and build
COPY . .
WORKDIR /app/src/StoryMark.Platform
RUN dotnet publish -c Release -o /out

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out .
ENTRYPOINT ["dotnet", "StoryMark.Platform.dll"]