
# WinLegMCP Server

Control old Microsoft Windows systems!

## Developing locally

```json
{
  "servers": {
    "WinLegMCP": {
      "type": "stdio",
      "command": "dotnet",
      "args": [ "run", "--project", "WinLegMCP" ]
    }
  }
}
```

## Using from NuGet

For both VS Code and Visual Studio, the configuration file uses the following server definition:

```json
{
  "servers": {
    "WinLegMCP": {
      "type": "stdio",
      "command": "dnx",
      "args": [ "WinLegMCP", "--yes" ]
    }
  }
}
```

