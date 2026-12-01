# Sample Todo Backend

A small ASP.NET Core Web API for todo items, used as the backend for sample todo frontends. It has a versioned REST API, OpenAPI documents with a [Scalar](https://scalar.com) UI, and a SignalR hub that pushes changes to connected clients in real time.

Data is kept in an in-memory database, so it resets every time the app restarts.

## Tech stack

- .NET 11 / ASP.NET Core
- Entity Framework Core (InMemory provider)
- [Asp.Versioning](https://github.com/dotnet/aspnet-api-versioning) for API versioning
- Microsoft.AspNetCore.OpenApi + [Scalar](https://github.com/scalar/scalar) for API documentation
- [Mapster](https://github.com/MapsterMapper/Mapster) for mapping entities to DTOs
- SignalR for real-time updates
- System.Linq.Dynamic.Core for sorting

## Getting started

Requires the [.NET 11 SDK](https://dotnet.microsoft.com/download).

```bash
cd todo-backend
dotnet run
```

The app listens on `http://localhost:5070` (or `https://localhost:7143` with the `https` launch profile, `dotnet run --launch-profile https`).

| What | URL |
| --- | --- |
| Scalar API reference | http://localhost:5070/scalar |
| OpenAPI document v1 | http://localhost:5070/openapi/v1.json |
| OpenAPI document v2 | http://localhost:5070/openapi/v2.json |
| SignalR hub | http://localhost:5070/todohub |

[`todo-backend/todo-backend.http`](todo-backend/todo-backend.http) has ready-made requests for VS Code / Visual Studio / Rider.

## API

The version is part of the URL (`/api/v1/...`). It can also be sent in an `api-version` header.

### v1

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/v1/todos` | List todos (paged, filterable, sortable) |
| `GET` | `/api/v1/todos/{id}` | Get a single todo |
| `POST` | `/api/v1/todos` | Create a todo |
| `PUT` | `/api/v1/todos/{id}` | Update a todo |
| `DELETE` | `/api/v1/todos/{id}` | Delete a todo |

Query parameters for `GET /api/v1/todos`:

| Parameter | Default | Description |
| --- | --- | --- |
| `page` | `1` | Page number |
| `pageCount` | `50` | Items per page (max 50) |
| `query` | | Case-insensitive search in the todo text |
| `orderBy` | `Value` | Property to sort by; append ` desc` for descending, e.g. `Created desc` |
| `done` | | `true` or `false` to filter by state |

Paging information is returned in the `X-Pagination` response header:

```json
{ "totalCount": 12, "pageSize": 50, "currentPage": 1, "totalPages": 1 }
```

Request bodies:

```jsonc
// POST /api/v1/todos
{ "value": "Buy milk" }

// PUT /api/v1/todos/{id}
{ "value": "Buy milk", "done": true }
```

A todo looks like this:

```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "value": "Buy milk",
  "done": false,
  "created": "2026-12-01T18:38:02.094472Z"
}
```

### v2

`GET /api/v2/todos` only returns the string `"2.0"`. It exists to show how versioning works.

## Real-time updates (SignalR)

Connect to the hub at `/todohub`. The server sends these events to all connected clients:

| Event | Payload |
| --- | --- |
| `todo-added` | The created todo |
| `todo-updated` | The updated todo |
| `todo-deleted` | The id of the deleted todo |

Example with `@microsoft/signalr`:

```ts
import { HubConnectionBuilder } from '@microsoft/signalr';

const connection = new HubConnectionBuilder()
  .withUrl('http://localhost:5070/todohub')
  .withAutomaticReconnect()
  .build();

connection.on('todo-added', (todo) => console.log('added', todo));
connection.on('todo-updated', (todo) => console.log('updated', todo));
connection.on('todo-deleted', (id) => console.log('deleted', id));

await connection.start();
```

## CORS

Allowed origins are set in [`Extensions/CorsExtension.cs`](todo-backend/Extensions/CorsExtension.cs): `http://localhost:4200`, `https://localhost:4200`, `http://localhost:4300`, `https://localhost`, and the `todofrontend://` app scheme. Add your frontend's URL there if it runs somewhere else.

## Project structure

```text
todo-backend/
├── Controllers/        # v1 and v2 TodosController
├── Extensions/         # CORS, versioning, OpenAPI, mapping and query helpers
├── Hubs/               # SignalR TodoHub
├── MappingProfiles/    # Mapster configuration
├── Models/             # Entity, DTOs and query parameters
├── Repositories/       # DbContext and TodoRepository
└── Program.cs          # App setup and middleware pipeline
```

## Deployment

Every push to `main` builds the app and deploys it to an Azure App Service (Linux, .NET 11) through the GitHub Actions workflow in [`.github/workflows/main_sample-todo-backend.yml`](.github/workflows/main_sample-todo-backend.yml). WebSockets are enabled on the App Service so SignalR can use them.
