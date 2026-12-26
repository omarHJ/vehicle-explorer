# Vehicle Explorer

Pick a car make and a model year, and see that make's models with their vehicle types. The data comes from the [NHTSA vPIC API](https://vpic.nhtsa.dot.gov/api/).

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/results-dark.png" />
  <img src="docs/results-light.png" alt="Ford's models of 2015. A car, a truck, a bus, an SUV and a bare chassis stand on a road, each with its number of models, and the models are in tiles below." />
</picture>

The backend is a .NET 10 Web API and the frontend is an Angular 22 app. [DECISIONS.md](DECISIONS.md) explains why they are built this way.

## Run it locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [Node.js](https://nodejs.org/) 24.15 or newer.

1. Get the code:

   ```bash
   git clone https://github.com/omarHJ/vehicle-explorer.git
   cd vehicle-explorer
   ```

2. Start the API:

   ```bash
   cd backend
   dotnet run --project src/VehicleExplorer.Api
   ```

3. Open a second terminal in the `vehicle-explorer` folder and start the frontend. `npm ci` can take a few minutes the first time.

   ```bash
   cd frontend
   npm ci
   npm start
   ```

4. Open <http://localhost:4200>.

The first request for a make takes a second or two, because the API waits for NHTSA. After that the answer comes from memory. Press Ctrl+C in both terminals to stop.

To try the API without the frontend, open <http://localhost:5000/scalar>. This page lists every route and lets you try it.

## Run the tests

From the `backend` folder:

```bash
dotnet test
```

From the `frontend` folder, after `npm ci`:

```bash
npx ng test --watch=false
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
frontend/
└── src/
    ├── app/lookup/                       the page, its parts and their tests
    └── styles.scss                       colours, font and the movement between views
```
