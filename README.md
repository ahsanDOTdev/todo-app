# TodoApp – ASP.NET Core (C#) REST API

For this technical test, I have built a simple, production-style REST API for a Todo App, built with **.NET 9**, **ASP.NET Core**, **MediatR**, **Dapper**, and **MySQL (Docker image)**.  

I have implemented the main operations required for a todo app (Create/Read/Update/Delete), repository pattern, request validation, cancellation tokens, and tests (xUnit + Moq + Postman). I have tried to make the code clear and self documenting, but have added commends where I think context or non standard patterns needed to be addressed. 

I have also added Swagger for documentation, which can be accessed with the `/swagger` endpoint.

My process was iterative:
- Researched the ORM to use and reviewed specification
- created basic project structure
- implementation done in vertical slices, starting with GET
- review and refactoring and simple suite of tests.

## Contents
- [Architecture and tech decisions](#architecture-and-tech-decisions)
- [Running the Project](#running-the-project)
- [API](#api)
- [Testing](#testing)
- [Future Improvements and Considerations](#Future-improvements-and-considerations)

## Architecture and Tech Decisions

- **API**: Thin controllers delegated to **MediatR** library as specified.
- **Application layer**: MediatR handlers. Each endpoint is a vertical slice: Request/Command/Query and Handler live together in sub directories for ease of maintenance.
- **Data access**: Repository pattern over **Dapper** + `MySqlConnector`. Dapper was chosen over EF Core as it is more lightweight but still robust.  This could be swapped out for EF Core if needed for scale. 
- **Validation**: Data Annotations on request DTOs.
- **Resilience**: Cancellation tokens passed in end-to-end, and I have implemented an optional Database bootstrap to create table on startup, for simplification for this technical assessment. In reality I would most use migration tooling.
- **Tests**: Simple Unit tests for the business logic in the handlers and a few focused controller tests for status codes being returned for specific cases.  I have added a basic Postman collection for end-to-end tests as specified.

## Running the Project

### Prerequisites
- Docker Desktop 
- .NET SDK 9

### 1) Start MySQL Docker container
At repo root:
```bash
docker compose up -d
```

### 2) Run the API
From repo root:
```bash
dotnet run --project src/TodoApp.Api
```
Swagger UI: `http://localhost:5277/swagger` - Check port configuration for API when running it.

## API

### Entity
```json
{
  "id": 1,
  "title": "string",
  "notes": "string|null",
  "isDone": false,
  "dueDate": "2025-10-01T00:00:00Z|null",
  "createdDate": "2025-09-29T12:34:56Z",
  "modifiedDate": "2025-09-29T13:00:00Z|null"
}
```

### Endpoints

| Method | Route                | Description                          | Success | Error |
|-------:|----------------------|--------------------------------------|--------:|------:|
| GET    | `/api/todos`         | List all todos (desc by CreatedDate) | 200     | —     |
| GET    | `/api/todos/{id}`    | Get by id                            | 200     | 404   |
| POST   | `/api/todos`         | Create (server sets `id`)            | 201     | 400   |
| PUT    | `/api/todos/{id}`    | Update (route id is source of truth) | 200     | 400/404 |
| DELETE | `/api/todos/{id}`    | Delete by id                         | 204     | 404   |

Notes:
- **POST** request body excludes `id` as the server generates it.
- **PUT** request body excludes `id` as the route id is internally).
- **DELETE** returns **404** if the row didn’t exist, but this could have been made idempotent by always returning 204.
- **ModifiedDate** in the entity added for good practice for database design for use for ordering and auditing.


## Testing

### Unit tests (xUnit + Moq)
From repo root:
```bash
dotnet test
```

### Postman
- Import:
    - `postman/TodoApp.postman_collection.json`
    - `postman/TodoApp.postman_environment.json`
- Running  the collection goes through end to end flow: Create → Get → Update → Delete 


## Future Improvements and Considerations

Below are some considerations for expanding on the depth and scope of this task, depending on requirements and timescale:

- I would implement roper migrations, such as EF Core Migrations (if implementing with EF Core) instead of the on-startup `CREATE TABLE` used for this technical assignment.
- I would have considered implementing Pagination & filtering for GET list; For a small todo list app pagination probably isn't required, however if the expected records are large, this would be necessary. Filtering options may be useful/required also.
- Authorisation and Authentication would be a consideration depending on how access would be required. 
- Observability should be added in a production grade service, such as structured logging and tracing in the handlers.
- I would have expanded on more comprehensive tests, looking at more edge cases and more end to end flows.