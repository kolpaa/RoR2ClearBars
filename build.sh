#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"

project=src/RoR2ClearBars.csproj
dotnet restore "$project" --locked-mode --configfile NuGet.config
dotnet build "$project" --no-restore --configuration Release
mkdir -p dist/RoR2ClearBars
cp src/bin/Release/netstandard2.1/RoR2ClearBars.dll dist/RoR2ClearBars/
