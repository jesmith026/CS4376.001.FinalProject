#!/usr/bin/env bash
# Runs the Library Management System demo (macOS / Linux).
#   ./run.sh         start the interactive CLI
#   ./run.sh test    run the unit tests
set -euo pipefail
cd "$(dirname "$0")"

if ! command -v dotnet >/dev/null 2>&1; then
  echo "The .NET SDK was not found. Install .NET 10 from https://dotnet.microsoft.com/download" >&2
  exit 1
fi

if [[ "${1:-}" == "test" ]]; then
  dotnet test
else
  dotnet run --project src/LibrarySystem.Cli
fi
