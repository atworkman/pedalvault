# PedalVault

A serverless guitar pedal collection management system built with C# and Azure Functions (isolated worker model).

## Current Milestone: V1 — Add a Pedal

Exposes a single HTTP-triggered function:

```http
POST /api/pedals
```

Accepts pedal details and returns a completed pedal record with a generated ID and UTC creation timestamp. No data is persisted in V1.

## Project Structure

```text
PedalVault/
├── src/
│   └── PedalVault.Functions/
│       ├── Functions/
│       ├── Models/
│       ├── Services/
│       ├── Program.cs
│       ├── host.json
│       └── local.settings.json
├── tests/
│   └── PedalVault.Functions.Tests/
├── docs/
├── .gitignore
├── README.md
├── CLAUDE.md
└── PedalVault.sln
```

## Prerequisites

- .NET 10 SDK
- Azure Functions Core Tools v4

## Build

```bash
dotnet build
```

## Run locally

```bash
cd src/PedalVault.Functions
func start
```

## Test

```bash
dotnet test
```
