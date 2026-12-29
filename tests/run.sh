#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
tmp=$(mktemp -d "$PWD/.tmp.XXXXXXXX")
trap 'rm -rf "$tmp"' EXIT

dotnet build Tests.csproj --nologo -c Release --artifacts-path "$tmp" -p:NuGetAudit=false
dotnet "$tmp/bin/Tests/release/Tests.dll"
