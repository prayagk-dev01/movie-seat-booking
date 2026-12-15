# Movie seat booking

An ASP.NET Core API for checking seat availability, holding seats temporarily and confirming a booking before the hold expires.

## Run locally

Use the .NET 8 SDK, SQL Server and the EF Core 8 CLI. Set `ConnectionStrings__DefaultConnection` in your shell to a disposable SQL Server database. The hold and confirmation actions use database transactions.

```sh
dotnet ef database update --project Booking.Api.csproj
ASPNETCORE_ENVIRONMENT=Development dotnet run --no-launch-profile --urls http://localhost:5080
```

Open [Swagger](http://localhost:5080/swagger) to inspect request schemas. With show 1 and seats loaded in the database, check availability with

```sh
curl http://localhost:5080/api/shows/1/seats/summary
```

## Check overlapping holds

In two clients, submit `POST /api/shows/1/seats/hold` for the same available seat at the same time. Verify only one client gets a valid hold. Submit its lock ID to `POST /api/shows/seats/confirm`. Check that the booked count increases by one and the held count returns to its original value. Treat two successful holds as a concurrency defect.
