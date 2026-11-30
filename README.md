# FunctionalFoundations
A place to practice the foundations of Functional Programming

## Development

Use the .NET 11 SDK. From the repository root, run `dotnet test` to execute the
domain unit tests or `dotnet run --project src/FunctionalFoundations.Api` to start
the API. Send `GET /health` to the listening URL to check that it is running.

Production projects live in `src/`. Group related code under `Features/<Feature>/`
within each project. Mirror the domain feature folders in
`tests/FunctionalFoundations.Domain.UnitTests/`.
