#!/bin/sh
set -eu

cd /workspace/backend

echo "Restoring .NET local tools..."
dotnet tool restore --tool-manifest .config/dotnet-tools.json

echo "Applying database migrations..."
dotnet tool run dotnet-ef database update \
  --project src/Infrastructure/JiuJitsuAcademyMembershipApp.Infrastructure.csproj \
  --startup-project src/Api/JiuJitsuAcademyMembershipApp.Api.csproj

echo "Starting backend API on 0.0.0.0:8080..."
exec dotnet run --project src/Api/JiuJitsuAcademyMembershipApp.Api.csproj --urls http://0.0.0.0:8080
