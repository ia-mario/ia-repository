# Version API

A minimal ASP.NET Core API targeting .NET 10. Install the .NET 10 SDK to build and run it.

```sh
dotnet run --urls http://localhost:5080
curl http://localhost:5080/version
```

`GET /version` returns HTTP 200 and JSON containing the running application's assembly version:

```json
{"version":"1.0.0.0"}
```

The value comes from the application assembly's `AssemblyName.Version`, rather than its file or informational version. To set it when building:

```sh
dotnet build --configuration Release -p:AssemblyVersion=2.3.4.5
dotnet bin/Release/net10.0/VersionApi.dll --urls http://localhost:5080
```

The endpoint then returns `{"version":"2.3.4.5"}`. CI builds with this custom assembly version and checks the HTTP status, JSON content type, and response body.
