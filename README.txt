# Estoque – Desafio Full Stack

## Requisitos
- .NET 8 SDK
- SQL Server (LocalDB ou SQLEXPRESS)
- Node 20 (LTS) e Angular CLI 20

## Back-end
1. Abra `Stock.Api` no Visual Studio.
2. Ajuste a connection string em `appsettings.json`.
3. Tools → NuGet Package Manager → Package Manager Console:
   - Add-Migration Initial
   - Update-Database
4. F5 (Swagger em https://localhost:7174).

## Front-end
1. cd stock-ui
2. npm i
3. Ajuste `src/environments/environment.ts` com a URL da API (ex.: https://localhost:7174).
4. ng serve (http://localhost:4200)

## Endpoints
- GET /api/Products
- GET /api/Movements?productCode=&text=&dateFrom=&dateTo=
- POST /api/Movements
- POST /api/Movements/{id}/reverse

## Observações
- Estorno cria uma nova movimentação inversa e bloqueia estorno duplicado.
