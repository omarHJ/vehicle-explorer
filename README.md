# Vehicle Explorer

[![CI](https://github.com/omarHJ/vehicle-explorer/actions/workflows/ci.yml/badge.svg)](https://github.com/omarHJ/vehicle-explorer/actions/workflows/ci.yml)

Pick a car make and a model year, and see that make's models with their vehicle types. The data comes from the [NHTSA vPIC API](https://vpic.nhtsa.dot.gov/api/).

**Live Demo: <https://d2ytw6eki6vg07.cloudfront.net>**

<picture>
  <source media="(prefers-color-scheme: dark)" srcset="docs/results-dark.png" />
  <img src="docs/results-light.png" alt="Ford's models of 2015. A car, a truck, a bus, an SUV and a bare chassis stand on a road, each with its number of models, and the models are in tiles below." />
</picture>

The backend is a .NET 10 Web API and the frontend is an Angular 22 app. Both run in Docker on AWS. [DECISIONS.md](DECISIONS.md) explains why they are built this way.

## Run it locally

Get the code first:

```bash
git clone https://github.com/omarHJ/vehicle-explorer.git
cd vehicle-explorer
```

### With Docker

You only need [Docker Desktop](https://www.docker.com/products/docker-desktop/), or Docker with Compose on Linux.

1. Build and start the app. The first time takes a few minutes.

   ```bash
   docker compose up --build
   ```

2. Open <http://localhost:8080>.

Press Ctrl+C to stop. `docker compose down` removes the containers.

### Without Docker

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and [Node.js](https://nodejs.org/) 24.15 or newer.

1. Start the API:

   ```bash
   cd backend
   dotnet run --project src/VehicleExplorer.Api
   ```

2. Open a second terminal in the `vehicle-explorer` folder and start the frontend. `npm ci` can take a few minutes the first time.

   ```bash
   cd frontend
   npm ci
   npm start
   ```

3. Open <http://localhost:4200>.

Press Ctrl+C in both terminals to stop.

To try the API without the frontend, open <http://localhost:5000/scalar>. This page lists every route and lets you try it.

The first request for a make takes a second or two, because the API waits for NHTSA. After that the answer comes from memory.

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

On every push, [GitHub Actions](.github/workflows/ci.yml) runs these tests, checks the formatting, builds both Docker images and checks that the app starts.

## API

| Route                                        | What it returns                                              |
| -------------------------------------------- | ------------------------------------------------------------ |
| `GET /api/makes`                             | All makes, sorted by name                                    |
| `GET /api/model-years`                       | The years to choose from, newest first                       |
| `GET /api/makes/{makeId}/models?year={year}` | The make's models for that year, each with its vehicle types |
| `GET /health`                                | `Healthy` when the API is running                            |

Errors are JSON in the standard [problem details](https://www.rfc-editor.org/rfc/rfc9457) format:

| Status | When                                              |
| ------ | ------------------------------------------------- |
| 400    | The make ID or the year is not valid              |
| 502    | NHTSA failed, or too many calls to it are waiting |
| 504    | NHTSA took too long                               |

## Project structure

```text
compose.yaml                              starts both containers
.github/workflows/ci.yml                  the checks that run on every push
backend/
├── Dockerfile
├── src/
│   ├── VehicleExplorer.Application/      types and rules
│   ├── VehicleExplorer.Infrastructure/   NHTSA client and cache
│   └── VehicleExplorer.Api/              routes, validation and errors
└── tests/
    └── VehicleExplorer.Tests/
frontend/
├── Dockerfile
├── nginx.conf                            serves the page and passes /api to the API
└── src/
    ├── app/lookup/                       the page, its parts and their tests
    └── styles.scss                       colours, font and the movement between views
```
