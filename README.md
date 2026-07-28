# Real-Time Financial Monitor

An MVP that ingests financial transactions over HTTP, broadcasts them live via SignalR, and renders them on a real-time dashboard for support agents.

## Architecture

```
[/add page] --POST /api/transactions--> [Ingestion Endpoint]
                                              |
                                   [TransactionService]
                                    /                \
                        [ITransactionStore]   [IHubContext<TransactionHub>]
                          (in-memory, lock-guarded)     |
                                                   broadcast "transactionReceived"
                                                         |
                                                    [SignalR Hub]
                                                         |
                                            [/monitor page: SignalR client]
                                                         |
                                          [batched state -> virtualized grid]
```

The store write and the SignalR broadcast are two separate side effects of one service call (`TransactionService.CreateAsync`): store first (source of truth), broadcast second.

### Why SignalR
Chosen over raw `Microsoft.AspNetCore.WebSockets` for built-in reconnection, a typed client SDK, and a hub abstraction that keeps connection-management code out of the application logic.

### Why in-memory storage
The MVP scope favors a fast, simple, fully thread-safe store over SQLite's setup/migration overhead. `InMemoryTransactionStore` is a `List<Transaction>` (newest-first, capped at 1,000) guarded by a plain `lock` — writes and trims are atomic, reads return a snapshot copy. Sits behind an `ITransactionStore` interface, so swapping to a persistent/shared store later doesn't touch calling code.

## Running locally

**Backend** (`.NET 8`):
```bash
cd Backend
dotnet run
```
Serves on `http://localhost:5202`. Swagger UI at `/swagger`.

**Frontend** (`React 19 + TypeScript + Vite`):
```bash
cd frontend
npm install
npm run dev
```
Serves on `http://localhost:5173`. Open `/add` (transaction simulator) and `/monitor` (live dashboard) in separate tabs.

**Tests**:
```bash
dotnet test Backend.Tests/Backend.Tests.csproj
```
19 tests covering the store's concurrency/capacity behavior, `TransactionService` validation logic, HTTP endpoint integration tests, and real SignalR broadcast tests (including a multi-client concurrent-broadcast test).

## Cloud-native / distributed architecture

See [`docs/adr/0001-distributed-realtime-sync.md`](docs/adr/0001-distributed-realtime-sync.md) for the full writeup of how this backend handles running as multiple replicas (the "5 pods" scenario). Short version: a Redis-backed SignalR backplane keeps real-time broadcasts consistent across pods; `docker-compose.yml` stands up two backend replicas + Redis to demonstrate it directly.

**Try it:**
```bash
docker compose up --build
```
This starts `redis`, `backend1` (port 8081), `backend2` (port 8082), and `frontend` (port 8090, served via nginx, built against `backend1`). Open `http://localhost:8090/monitor` and `http://localhost:8090/add` — a client connected to backend2's hub receives broadcasts triggered by POSTs to backend1, proving the cross-pod fan-out works.

**Kubernetes**: `k8s/deployment.yaml` (3 replicas, resource limits, `/health` readiness & liveness probes) and `k8s/service.yaml` show how this would deploy to a cluster.

## Known limitations
- No authentication/authorization.
- In-memory store does not persist across process restarts, and (per the ADR) does not itself synchronize across replicas — only the real-time broadcast layer does via the Redis backplane.
- No `.env.production` is committed; a real deployment should set `VITE_API_BASE_URL` at build/deploy time (the Docker/K8s setup illustrates the mechanism, not a fully wired production config).
