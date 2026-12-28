#!/bin/sh

dotnet build server/WinLeg          -f net40     -o dist/vm
dotnet build client/WinLegMCP.Http  -r linux-x64 -o dist/http
dotnet build client/WinLegMCP.Stdio -r linux-x64 -o dist/stdio


