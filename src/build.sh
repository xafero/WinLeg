#!/bin/sh

dotnet publish server/WinLeg          -c Release -f net40     -o dist/vm
dotnet publish client/WinLegMCP.Http  -c Release -r linux-x64 -o dist/http
dotnet publish client/WinLegMCP.Stdio -c Release -r linux-x64 -o dist/stdio

rm -f dist/vm/*.pdb
rm -f dist/winleg.7z
7z a -mx=9 dist/winleg.7z ./dist/vm/*
rm -f dist/floppy.img
mkfs.msdos -C dist/floppy.img 2880
mcopy -o -i dist/floppy.img dist/winleg.7z ::/WINLEG.7Z

cd dist
python3 -m http.server
cd ..

