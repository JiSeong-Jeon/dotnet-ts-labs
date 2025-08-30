# Your Repo

Monorepo for C#/.NET (WPF, gRPC) + C++/CLI + Electron/TypeScript.

## Quick Start

### .NET gRPC Server
    dotnet run --project core/Server/Core.Server.csproj

### Electron Dev
    npm install
    npm run -w @app/renderer dev
    npm run -w @app/main start
