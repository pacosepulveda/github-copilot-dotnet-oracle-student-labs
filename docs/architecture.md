# Insurance Claims Platform — baseline P00

Fictional training application, unrelated to any real company. Three projects: API (HTTP), Application (domain and repository contract), Infrastructure (Oracle ODP.NET). DbTool initializes isolated schema and executes SQL/PLSQL files; xUnit tests coverage rules. No real identities, authorization or production deployment in P00.

```mermaid
flowchart TD
  A[VS Code / Copilot] --> B[ASP.NET Core API]
  B --> C[Application contracts]
  B --> D[Oracle repository]
  D --> E[(Oracle Free / FREEPDB1)]
  F[DbTool] --> E
  G[xUnit] --> C
```

Baseline is read-only: GET /health, /policies/{id}, /claims/{id}, /claims, /openapi/v1.json. POST, filters, status updates and authorization are introduced by later labs. Oracle package PKG_CLAIMS exposes total_amount; policy 101 total 1500. No public DB port; API port 8080 must remain private. SQL files use the delimiter `-- @statement` between commands (not SQL*Plus slash commands). For a standalone SELECT omit trailing semicolon. PL/SQL package statements retain their final semicolon. Only trusted lab scripts; SQL tool has schema-owner privileges in disposable DB.
