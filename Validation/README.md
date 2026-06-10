# Game Tournament API

Detta är ett ASP.NET Core Web API för att hantera turneringar.

## Funktioner

* CRUD för tournaments
* GET all tournaments
* GET tournament by id
* Search via query parameter
* POST create tournament
* PUT update tournament
* DELETE tournament
* DTOs används istället för entities direkt i endpoints
* Validering med DataAnnotations
* Entity Framework Core
* SQL Server
* Migrations
* Async controllers, services och database calls
* Dependency Injection med AddScoped

## Projektstruktur

Projektet är uppdelat i följande mappar:

* Controllers
* Services
* Dtos
* Data
* Models
* Validation

## Entity

Tournament innehåller:

* Id
* Title
* Description
* MaxPlayers
* Date

## DTOs

Projektet använder tre DTOs:

* TournamentCreateDto
* TournamentUpdateDto
* TournamentResponseDto

Create och Update innehåller inget Id. Response innehåller Id men inte Description.

## Validering

Validering finns på DTOs:

* Title är obligatorisk
* Title måste vara minst 3 tecken
* Date får inte vara i dåtid

## Endpoints

* GET /api/tournaments
* GET /api/tournaments?search=Winter
* GET /api/tournaments/{id}
* POST /api/tournaments
* PUT /api/tournaments/{id}
* DELETE /api/tournaments/{id}

## Databas

Projektet använder SQL Server med Entity Framework Core Code First.

Connection string finns i appsettings.json.

## Köra projektet

1. Återställ paket:

dotnet restore

2. Skapa databasen:

dotnet ef database update

3. Starta API:t:

dotnet run

Exempel på endpoint:

http://localhost:5216/api/tournaments
