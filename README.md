# Gamestore — Game Catalog REST API

REST API for a **Game Catalog** built with **ASP.NET Core (.NET 10)** following **Clean Architecture**, **CQRS (MediatR)**, **FluentValidation**, **LanguageExt** (`Option<T>`, `Either<L, R>`), and **EF Core + PostgreSQL**.

## Domain Theme & Role Mapping

**Theme:** Game Catalog (`Gamestore`)

| Requirement Role | Domain Type | Table / Column | Key Fields & Relations |
|---|---|---|---|
| **Main entity** | `Game` (`GameId`) | `games` | `Id`, `Title` (unique, 3–255), `Description` (3–500), `CreatedAt` (UTC), `UpdatedAt` (UTC, nullable), `Attributes`; M:N with `Genre`, 1:N with `GameImage` |
| **Group entity** | `Genre` (`GenreId`) | `genres` | `Id`, `Name` (unique, max 255), `CreatedAt` (UTC); M:N with `Game` |
| **Link entity** | `GameGenre` | `game_genres` | Composite PK (`game_id`, `genre_id`), no surrogate key; `Cascade` on `Game`, `Restrict` on `Genre` |
| **Attachment entity** | `GameImage` (`GameImageId`) | `game_images` | `Id`, `OriginalName`, `GameId`; belongs to `Game` (`Cascade` delete) |
| **Attributes value object** | `GameAttributes` | `games.attributes` (`jsonb`) | Owned by `Game` via `OwnsOne(...).ToJson()`; nullable properties: `ReleaseYear`, `Developer`, `Publisher`, `AgeRating` + `GameAttributes.Empty()` |

## Architecture

```text
src/
  REST-API-final.slnx
  Gamestore/
    Domain/          # Entities, strongly-typed IDs, owned value object (no external deps)
    Application/     # MediatR commands/handlers, DTOs, FluentValidation validators & pipeline,
                     # LanguageExt error hierarchies, repository/query/service interfaces
    Infrastructure/  # EF Core PostgreSQL DbContext, snake_case naming, converters,
                     # entity configurations, migrations, repositories, service stubs
    API/             # Controllers, request models, validation filter & exception handler,
                     # centralized error-to-HTTP mapping, Scalar OpenAPI, composition root
tests/
  Tests.Data/        # Static test data factories (depends on Domain only)
  Tests.Common/      # IntegrationTestWebFactory (Testcontainers.PostgreSql), BaseIntegrationTest,
                     # FakeEmailSendingService test double
  Api.Tests.Integration/  # End-to-end integration tests for Genres, Games, and GameImages
```

## Endpoints

| Method & Route | Description | Status Codes |
|---|---|---|
| `GET /genres` | List all genres | `200` |
| `GET /genres/{id}` | Get a genre by ID | `200`, `400`, `404` |
| `POST /genres` | Create a genre | `201`, `400`, `409` |
| `GET /games` | List all games with assigned genres and images | `200` |
| `GET /games/{id}` | Get a game by ID | `200`, `400`, `404` |
| `POST /games` | Create a game with genre IDs & attributes; triggers email notification | `201`, `400`, `404`, `409` |
| `PUT /games` | Update title, description, attributes, and re-sync genre links in one DB transaction | `200`, `400`, `404`, `409` |
| `DELETE /games/{id}` | Delete a game (cascades links and image attachments) | `204`, `400`, `404` |
| `POST /games/{id}/images` | Upload an image (`multipart/form-data`), save record, store at `{gameId}/{imageId}{ext}` | `201`, `400`, `404` |

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/) (or newer)
- [Docker](https://www.docker.com/) (for local PostgreSQL and Testcontainers integration tests)

## How to Run the API Locally

1. Start a local PostgreSQL instance (matches the default connection string in `src/Gamestore/API/appsettings.Development.json`):

   ```bash
   docker run --name gamestore-postgres -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=gamestore_db -p 5432:5432 -d postgres:latest
   ```

2. Run the API project (EF Core migrations are applied automatically on startup):

   ```bash
   dotnet run --project src/Gamestore/API/API.csproj
   ```

3. Open the **Scalar** API documentation UI in Development:
   - `http://localhost:5272/scalar/v1`
   - OpenAPI JSON document: `http://localhost:5272/openapi/v1.json`

## How to Run the Tests

Integration tests use **Testcontainers.PostgreSql** and do not require a locally running PostgreSQL instance — only a running Docker daemon.

```bash
dotnet test src/REST-API-final.slnx
```

