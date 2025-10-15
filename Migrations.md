```mermaid
sequenceDiagram
  participant Host as "WebHost"
  participant HS as "DbSeedHostedService"
  participant Scope as "IServiceScope"
  participant Ctx as "AppDbContext"
  participant Seed as "AppDbContextSeed"
  participant Db as "PostgreSQL"

  Host->>HS: StartAsync
  alt Environment == Development
    HS->>Scope: CreateScope
    Scope-->>HS: scope
    HS->>Ctx: GetRequiredService<AppDbContext>
    HS->>Ctx: Database.MigrateAsync
    Ctx->>Db: aplicar migraciones
    HS->>Seed: SeedAsync (Ctx)
    Seed->>Db: INSERT si vacío
    HS-->>Host: listo
  else Production
    HS-->>Host: no hace nada
  end
```
