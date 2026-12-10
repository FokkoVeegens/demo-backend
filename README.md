# demo-backend

ASP.NET Core Web API with a hardcoded car inventory (no database, no authentication).

## Run

```powershell
dotnet run --launch-profile http
```

- Swagger UI: http://localhost:5257/swagger
- `GET /api/cars` – all cars
- `GET /api/cars/{id}` – a single car (404 if not found)
