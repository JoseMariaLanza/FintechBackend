```mermaid
sequenceDiagram
  participant Client
  participant MW as "Middleware"
  participant Ctrl as "AccountsController"
  participant Med as "MediatR"
  participant Val as "ValidationBehavior (FluentValidation)"
  participant CH as "TransferFundsCommandHandler"
  participant Repo as "IAccountRepository / AccountRepository"
  participant Db as "PostgreSQL"

  Client->>MW: POST /api/accounts/transfer {from,to,amount}
  MW->>Ctrl: pasa request
  Ctrl->>Med: Send TransferFundsCommand
  Med->>Val: validar reglas
  alt inválido
    Val-->>MW: lanzar ValidationException
    MW-->>Client: 400 Bad Request { errors[] }
  else válido
    Val->>CH: delegar handler
    CH->>Repo: GetByIdAsync (from), GetByIdAsync (to)
    Repo->>Db: SELECT ...
    Db-->>Repo: cuentas
    CH->>CH: reglas de dominio: Debit / Credit
    CH->>Repo: SaveChangesAsync
    Repo->>Db: UPDATE ...
    CH-->>Val: Unit
    Val-->>Med: Unit
    Med-->>Ctrl: Unit
    Ctrl-->>Client: 204 No Content
  end
```
