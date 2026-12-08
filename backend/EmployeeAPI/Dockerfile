
# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

# Copy project file
COPY ["EmployeeAPI.csproj", "./"]

# Restore dependencies
RUN dotnet restore "EmployeeAPI.csproj"

# Copy remaining source code
COPY . .

# Publish application
RUN dotnet publish "EmployeeAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false


# Stage 2: Run the application
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

# Copy published files from build stage
COPY --from=build /app/publish .

# Start application
ENTRYPOINT ["dotnet", "EmployeeAPI.dll"]
