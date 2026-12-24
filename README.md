# Vehicle Explorer

Pick a car make and a model year, and see that make's models with their vehicle types. The data comes from the [NHTSA vPIC API](https://vpic.nhtsa.dot.gov/api/).

The backend is a .NET 10 Web API. [DECISIONS.md](DECISIONS.md) explains why it is built this way.

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

1. Get the code and go to the backend folder:

   ```bash
   git clone https://github.com/omarHJ/vehicle-explorer.git
   cd vehicle-explorer/backend
   ```

2. Start the API:

   ```bash
   dotnet run --project src/VehicleExplorer.Api
   ```

3. Open <http://localhost:5000/scalar>. This page lists every route and lets you try it.

The first request for a make takes a second or two, because it waits for NHTSA. After that the answer comes from memory. Press Ctrl+C to stop the API.

## Run the tests

From the `backend` folder:

```bash
dotnet test
```

The tests use sample answers, so they do not call NHTSA.

## API

| Route                                        | What it returns                                              |
| -------------------------------------------- | ------------------------------------------------------------ |
| `GET /api/makes`                             | All makes, sorted by name                                    |
| `GET /api/model-years`                       | The years to choose from, newest first                       |
| `GET /api/makes/{makeId}/models?year={year}` | The make's models for that year, each with its vehicle types |
| `GET /health`                                | `Healthy` when the API is running                            |

Errors are JSON in the standard [problem details](https://www.rfc-editor.org/rfc/rfc9457) format:

| Status | When                                 |
| ------ | ------------------------------------ |
| 400    | The make ID or the year is not valid |
| 502    | NHTSA failed                         |
| 504    | NHTSA took too long                  |

## Project structure

```text
backend/
├── src/
│   ├── VehicleExplorer.Application/      types and rules
│   ├── VehicleExplorer.Infrastructure/   NHTSA client and cache
│   └── VehicleExplorer.Api/              routes, validation and errors
└── tests/
    └── VehicleExplorer.Tests/
```
