#!/bin/sh

dotnet publish tools/WinLeg.Con -c Release -f net40           -o dist/con/net4
dotnet publish tools/WinLeg.Con -c Release -f net10.0-windows -o dist/con/net10

