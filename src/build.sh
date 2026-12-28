#!/bin/sh

dotnet build client/WinLegMCP.Http  -r linux-x64 -o dist/http
dotnet build client/WinLegMCP.Stdio -r linux-x64 -o dist/stdio

