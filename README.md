# wallet-project

Ví điện tử / sổ cái giao dịch (double-entry ledger) — portfolio project cho vị trí Backend .NET Developer.

## Cấu trúc

- `backend/` — .NET 9, Clean Architecture (CQRS/MediatR, EF Core, Hangfire, SignalR)
- `apps/web/` — Next.js
- `apps/mobile/` — React Native / Expo
- `packages/` — code dùng chung giữa web & mobile (types, api-client, state, ui-tokens)

## Bắt đầu

```bash
# Backend
cd backend && dotnet restore

# Frontend (web + mobile)
pnpm install

# Local dev (backend + postgres + redis)
docker compose up
```

Xem `docs/architecture.md` để biết chi tiết thiết kế.
