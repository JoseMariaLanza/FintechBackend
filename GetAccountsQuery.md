```mermaid
sequenceDiagram
  participant Client
  participant MW as "Middleware"
  participant Ctrl as "AccountsController"
  participant Med as "MediatR"
  participant Val as "ValidationBehavior (FluentValidation)"
  participant QH as "GetAccountByIdHandler"
  participant Repo as "IAccountRepository / AccountRepository"
  participant Db as "PostgreSQL"

  Client->>MW: GET /api/accounts/{id}
  MW->>Ctrl: pasa request
  Ctrl->>Med: Send GetAccountByIdQuery
  Med->>Val: ejecutar pipeline
  Val->>QH: delegar handler
  QH->>Repo: GetByIdAsync (id)
  Repo->>Db: SELECT ...
  Db-->>Repo: Account
  Repo-->>QH: Account
  QH->>QH: Mapster → AccountDto
  QH-->>Val: AccountDto
  Val-->>Med: AccountDto
  Med-->>Ctrl: AccountDto
  Ctrl-->>Client: 200 OK (JSON) / 404 si null
```
