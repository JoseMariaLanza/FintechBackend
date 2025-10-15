```mermaid
flowchart LR
  subgraph API ["Fintech.API (Web)"]
    C["Controller\nAccountsController"]
    MW["ExceptionHandling\nMiddleware"]
    Swagger["Swagger UI"]
    Serilog["Serilog Logging"]
  end

  subgraph APP ["Fintech.Application"]
    M["MediatR Bus"]
    VB["Validation Pipeline\n(FluentValidation)"]
    QH["Query Handler\nGetAccountById"]
    CH["Command Handler\nTransferFunds"]
    Mapster["Mapster Mapper"]
    Ports[["Interfaces (Ports)\nIAccountRepository"]]
  end

  subgraph INFRA ["Fintech.Infrastructure"]
    Repo["AccountRepository (EF Core)"]
    DbCtx["AppDbContext"]
    Db["PostgreSQL"]
    Seed["AppDbContextSeed"]
  end

  subgraph BOOT ["Startup"]
    HS["DbSeedHostedService (Only Development)"]
  end

  MW --> C
  C -- "_mediator.Send(...)" --> M
  M --> VB
  VB --> QH
  VB --> CH
  QH --> Mapster
  CH --> Repo
  QH --> Repo
  Repo --> DbCtx --> Db
  Ports --- Repo
  HS --> DbCtx
  HS --> Seed
  API --> Swagger
  API --> Serilog
```
