Pet database API is simple .NET minimal API project for managing pet and owner information using a SQLite database. 

Features:
- Add new owners (name + phone number)
- Add new pets (name + species + ownerId)
- Look up owner's phone number by pet name
- SQLite database created automatically at startup
- Swagger UI available in development mode

Technologies used: 
- .NET 9 Minimal API
- SQLite (Microsoft.Data.Sqlite)
- Swagger / Swashbuckle
- C#

How to use: 
- git clone https://github.com/sallasukka/Pet-database-API
- cd Pet-database-API
- dotnet restore
- dotnet run

Swagger UI available at http://localhost:port/swagger

(Program1.cs is another version of the same database)
