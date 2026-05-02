[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](./LICENSE)

# HexagonalShop — Hexagonal Architecture + CQRS + MediatR

A sample .NET 8 project demonstrating **Hexagonal Architecture** (Ports & Adapters)
combined with the **CQRS** pattern using **MediatR**. The goal is a clean separation
between business logic and infrastructure concerns — the domain has zero external
dependencies.

---

## Architecture Overview

```
┌─────────────────────────────────────────────────┐
│                  Presentation                   │  Console App / API
│              (DI wiring, entry point)           │
└────────────────────────┬────────────────────────┘
                         │
┌────────────────────────▼────────────────────────┐
│                  Application                    │  Commands, Queries, Handlers
│               CQRS via MediatR                  │
└──────────┬─────────────────────────┬────────────┘
           │                         │
┌──────────▼──────────┐   ┌──────────▼────────────┐
│       Domain        │   │    Infrastructure      │
│  Entities, Ports    │   │  Adapters (Repos, API) │
│  (no dependencies)  │   │  SQLite, InMemory,     │
└─────────────────────┘   │  FakeStore Proxy       │
                          └────────────────────────┘
```

---

## Project Structure

```
HexagonalShop/
├── HexagonalShop.sln
│
├── HexagonalShop.Domain/               ← Core domain (zero dependencies)
│   ├── Entities/
│   │   └── Product.cs                  ← Product entity
│   └── Interfaces/
│       ├── IProductRepository.cs       ← Port: database interaction
│       └── IProductProxy.cs            ← Port: external API interaction
│
├── HexagonalShop.Application/          ← Business logic / CQRS
│   ├── Commands/
│   │   ├── CreateProductCommand.cs
│   │   └── DeleteProductCommand.cs
│   ├── Queries/
│   │   ├── GetAllProductsQuery.cs
│   │   └── SearchProductsByNameQuery.cs
│   └── Handlers/
│       ├── CreateProductCommandHandler.cs
│       ├── DeleteProductCommandHandler.cs
│       ├── GetAllProductsQueryHandler.cs
│       └── SearchProductsByNameHandler.cs
│
├── HexagonalShop.Infrastructure/       ← Adapters (port implementations)
│   ├── Repositories/
│   │   ├── InMemoryProductRepository.cs
│   │   └── DatabaseProductRepository.cs  ← SQLite
│   └── Proxy/
│       └── FakeStoreProductProxy.cs    ← External API adapter
│
└── HexagonalShop.Presentation/         ← Entry point
    └── Program.cs                      ← Console app + DI container
```

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- VS Code + [C# Dev Kit](https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit) **or** JetBrains Rider

### Run

```bash
cd HexagonalShop.Presentation
dotnet run
```

---

## Switching the Repository Implementation

In `Program.cs`, swap out the registered implementation to change the storage backend:

```csharp
// In-memory (default — no setup required):
services.AddSingleton<IProductRepository, InMemoryProductRepository>();

// SQLite (creates products.db automatically):
services.AddSingleton<IProductRepository, DatabaseProductRepository>();
```

---

## External API

The proxy adapter fetches real product data from
[fakestoreapi.com](https://fakestoreapi.com/products) — a free public REST API
used here as a stand-in for any third-party product source.

---

## Key Concepts

| Concept                    | Description                                                                                     |
| -------------------------- | ----------------------------------------------------------------------------------------------- |
| **Hexagonal Architecture** | Domain defines _what_ it needs via interfaces (Ports); Infrastructure provides _how_ (Adapters) |
| **CQRS**                   | Commands mutate state (`Create`, `Delete`); Queries only read it (`GetAll`, `SearchByName`)     |
| **MediatR**                | Decouples callers from handlers — Presentation sends a request, MediatR routes it               |
| **DI**                     | `Microsoft.Extensions.DependencyInjection` wires everything together in `Program.cs`            |

---

## Dependencies

| Package                                    | Used in                             |
| ------------------------------------------ | ----------------------------------- |
| `MediatR`                                  | Application, Presentation           |
| `Microsoft.Extensions.DependencyInjection` | Presentation                        |
| `Microsoft.Extensions.Http`                | Presentation (HttpClient for proxy) |
| `Microsoft.Data.Sqlite`                    | Infrastructure                      |
