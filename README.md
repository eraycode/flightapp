* Onderwerp:  Luchthaven *-\* Vlucht *-1 Piloot


## Sprint 1
```mermaid
classDiagram
    class Airport {
        +string Name
        +int AirportId
        +string Location
        +string Country
        +List<Flight> Flights
    }
    class Flight {
        +string FlightId
        +List<Airport> Airports
        +Pilot Pilot
        +DateTime DepartureDate
        +double Duration
        +FlightType Type
        +string Name
        +double? Width
    }

    class Pilot {
        +int PilotId
        +string Name
        +int Age
        +decimal? FlightHours
    }

    Airport "*" -- "*" Flight
    Flight "*" -- "1" Pilot

  ```

## Sprint 3
### Beide zoekcriteria ingevuld datum+tijd (DateTime) en vluchttype
```sql
SELECT "f"."FlightId", "f"."DepartureDateTime", "f"."Duration", "f"."Type" 
FROM "Flights" AS "f"
WHERE "f"."Type" = @__flightType_Value_0
AND rtrim(rtrim(strftime('%Y-%m-%d %H:%M:%f', "f"."DepartureDateTime", 'start of day'), '0'), '.') = @__date_Value_Date_1
``` 
### Enkel zoeken op type vlucht

```sql
SELECT "f"."FlightId", "f"."DepartureDateTime", "f"."Duration", "f"."Type"
FROM "Flights" AS "f"
WHERE "f"."Type" = @__flightType_Value_0
```
### Enkel zoeken op vlucht datum+tijd (DateTime)

```sql
SELECT "f"."FlightId", "f"."DepartureDateTime", "f"."Duration", "f"."Type"
FROM "Flights" AS "f"
WHERE rtrim(rtrim(strftime('%Y-%m-%d %H:%M:%f', "f"."DepartureDateTime", 'start of day'), '0'), '.') = @__date_Value_Date_0
```
### Beide zoekcriteria leeg
```sql
SELECT "f"."FlightId", "f"."DepartureDateTime", "f"."Duration", "f"."Type", "f"."PilotId"
FROM "Flights" AS "f"
```

## Sprint 4
```mermaid
classDiagram
    class Airport
    class FlightAirport
    class Flight
    class Pilot

    Airport "1" -- "*" FlightAirport
    FlightAirport "*" -- "1" Flight
    Flight "*" -- "1" Pilot
```

## Sprint 6

  ### Nieuwe piloot

### Request
```http request
POST https://localhost:7110/api/pilots HTTP/1.1
Accept: application/json
Content-Type: application/json

{
  "name": "Will Smith",
  "age": 38,
  "flightHours": 1200
}
```
### Response
```http request
HTTP/1.1 201 Created
Content-Type: application/json; charset=utf-8

{
  "pilotId": 3,
  "name": "Will Smith",
  "age": 38,
  "flightHours": 1200
}
```

## Sprint 7
## Admin

**Email:** admin@kdg.be  
**Password:** Admin123!

## Users

**Email:** eray@kdg.be  
**Password:** Test123!

**Email:** john@kdg.be  
**Password:** Test123!

**Email:** jane@kdg.be  
**Password:** Test123!

**Email:** mike@kdg.be  
**Password:** Test123!

**Email:** emma@kdg.be  
**Password:** Test123!

## Eerste API request: create pilot [unauthorized]
```sql
POST https://localhost:7110/api/pilots HTTP/1.1
Accept: application/json
Content-Type: application/json

{
"name": "Will Smith",
"age": 38,
"flightHours": 1200
}
```
### Antwoord op eerste API request: create pilot [unauthorized]
```sql
HTTP/1.1 401 Unauthorized
Content-Length: 0
Location: https://localhost:7110/Identity/Account/Login?ReturnUrl=%2Fapi%2Fpilots
Response code: 401 (Unauthorized);
```

## Tweede API request
```sql
POST https://localhost:7110/api/pilots HTTP/1.1
Content-Type: application/json
Cookie: .AspNetCore.Identity.Application= xxxx;

{
  "name": "Will Smith",
  "age": 38,
  "flightHours": 1200
}
```

### Antwoord op tweede API request
```sql
HTTP/1.1 201 Created
Content-Length: 0
Response code: 201 (Created);
```

# Sprint 8
```shell 
 dotnet test 
``` 

![Code coverage](codecoverage.png)

### Authorization requirements
`Tests.IntegrationTests.FlightsControllerTest`

### Verification
`Tests.UnitTests.ManagerTests`

[Link naar test report (2 van 19 slaagden niet in Gitlab, wel in Rider & terminal)](ONGELDIGE LINK)
```shell 
dotnet test --no-restore --logger junit --collect "Xplat Code Coverage"
```

Geen code coverage rapport in Artifacts doordat niet alle tests slagen in Gitlab.
