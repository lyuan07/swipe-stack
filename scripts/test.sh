#!/usr/bin/env sh
set -eu

export DOTNET_CLI_HOME="${DOTNET_CLI_HOME:-/private/tmp/swipe-stack-dotnet}"
export NUGET_PACKAGES="${NUGET_PACKAGES:-/private/tmp/swipe-stack-nuget}"
export DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1
export DOTNET_NOLOGO=1

dotnet run --project tests/SwipeStack.Core.Specs/SwipeStack.Core.Specs.csproj
node --check prototype/app.js

