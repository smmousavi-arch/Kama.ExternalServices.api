# Kama.ExternalService.Sdk.SabtAhval

Client SDK for consuming SabtAhval (civil registration) endpoints from the Kama External Services API.

## Installation

```
dotnet add package Kama.ExternalService.Sdk.SabtAhval
```

## Registration

### Option 1 — configuration section (recommended)

Add the following section to `appsettings.json`:

```json
{
  "SabtAhvalClient": {
    "BaseUrl": "https://kama-ext-api.example.com",
    "ApiKey": "your-api-key",
    "Timeout": "00:00:30"
  }
}
```

Then register in `Program.cs`:

```csharp
builder.Services.AddSabtAhvalClient(builder.Configuration);
```

### Option 2 — inline configuration

```csharp
builder.Services.AddSabtAhvalClient(options =>
{
    options.BaseUrl = "https://kama-ext-api.example.com";
    options.ApiKey  = "your-api-key";
    options.Timeout = TimeSpan.FromSeconds(30);
});
```

### Adding resilience (optional)

`AddSabtAhvalClient` returns an `IHttpClientBuilder`, so you can chain any standard resilience handler:

```csharp
builder.Services
    .AddSabtAhvalClient(builder.Configuration)
    .AddStandardResilienceHandler();
```

## Configuration options

| Property  | Type       | Default    | Description                                   |
|-----------|------------|------------|-----------------------------------------------|
| `BaseUrl` | `string`   | *(required)* | Base URL of the Kama External Services API  |
| `ApiKey`  | `string?`  | `null`     | Sent as `X-Api-Key` header when provided      |
| `Timeout` | `TimeSpan` | `00:00:30` | Per-request timeout                           |

## Usage

Inject `ISabtAhvalClient` wherever you need it:

```csharp
public class MyService(ISabtAhvalClient sabtAhvalClient)
{
    public async Task<string> GetFullNameAsync(string nationalCode, DateOnly birthDate)
    {
        SabtAhvalResponse<PersonInformation> response =
            await sabtAhvalClient.GetPersonInformationAsync(nationalCode, birthDate);

        if (!response.IsSuccess)
            throw new Exception($"[{response.ErrorCode}] {response.ErrorMessage}");

        return $"{response.Data!.FirstName} {response.Data.LastName}";
    }
}
```

### Get person information

```csharp
SabtAhvalResponse<PersonInformation> response =
    await sabtAhvalClient.GetPersonInformationAsync(
        nationalCode: "1234567890",
        birthDate: new DateOnly(1370, 5, 15));

if (response.IsSuccess)
{
    PersonInformation person = response.Data!;
    Console.WriteLine($"{person.FirstName} {person.LastName}");
    Console.WriteLine($"Father: {person.FatherName}");
    Console.WriteLine($"Dead:   {person.IsDead}");
}
else
{
    Console.WriteLine($"Error {response.ErrorCode}: {response.ErrorMessage}");
}
```

### Get person image

```csharp
SabtAhvalResponse<byte[]> response =
    await sabtAhvalClient.GetPersonImageAsync(
        nationalCode:  "1234567890",
        serialNumber:  "A1B2C3D4");

if (response.IsSuccess)
{
    await File.WriteAllBytesAsync("photo.jpg", response.Data!);
}
```

## Models

### `PersonInformation`

| Property          | Type     | Description                     |
|-------------------|----------|---------------------------------|
| `NationalCode`    | `string` | 10-digit national ID             |
| `FirstName`       | `string` | First name                       |
| `LastName`        | `string` | Last name                        |
| `FatherName`      | `string` | Father's first name              |
| `BCNumber`        | `string` | Birth certificate number         |
| `Gender`          | `int`    | `1` = male, `2` = female         |
| `IsDead`          | `bool`   | Whether the person is deceased   |
| `BirthDateJalali` | `string` | Birth date in Jalali calendar    |
| `SerialNumber`    | `string` | ID card serial number            |

### `SabtAhvalResponse<T>`

| Property       | Type      | Description                                    |
|----------------|-----------|------------------------------------------------|
| `IsSuccess`    | `bool`    | `true` when the call succeeded                 |
| `Data`         | `T?`      | Payload — non-null when `IsSuccess` is `true`  |
| `ErrorCode`    | `string?` | Machine-readable error code on failure         |
| `ErrorMessage` | `string?` | Human-readable error description on failure    |

## Error handling

Transport-level failures (no network, DNS errors, timeouts) surface as `HttpRequestException` or `TaskCanceledException` and are not caught by the SDK — handle them at the call site or via a resilience handler (see above).

API-level failures (validation errors, not-found, service unavailable) are returned as `SabtAhvalResponse<T>` with `IsSuccess = false` and the corresponding `ErrorCode`/`ErrorMessage`.
