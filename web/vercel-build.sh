#!/usr/bin/env bash
# Vercel runs this to build the web version (see vercel.json in the main folder).
# Vercel's computers don't have .NET, so we download it first, then make the website in dist/wwwroot.
set -euo pipefail
cd "$(dirname "$0")/.."

# Lets .NET run without the "ICU" language library, which Vercel's computers may not have.
export DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=1
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_NOLOGO=1

if ! command -v dotnet > /dev/null; then
    command -v tar > /dev/null || dnf install -y tar gzip   # needed to unpack the download
    installer="$(mktemp)"
    curl -fsSL https://dot.net/v1/dotnet-install.sh -o "$installer"
    bash "$installer" --channel 11.0 --install-dir "$HOME/.dotnet"
    export PATH="$HOME/.dotnet:$PATH"
fi

dotnet publish web -c Release -o dist
