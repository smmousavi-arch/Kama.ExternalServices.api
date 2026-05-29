using System.Globalization;
using Kama.ExternalService.Sdk.SabtAhval;
using Kama.ExternalService.Sdk.SabtAhval.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSabtAhvalClient(builder.Configuration);

IHost host = builder.Build();

ISabtAhvalClient client = host.Services.GetRequiredService<ISabtAhvalClient>();
IConfiguration config = host.Services.GetRequiredService<IConfiguration>();

string nationalCode = config["Sample:NationalCode"] ?? throw new InvalidOperationException("Sample:NationalCode not configured.");
string birthDateRaw = config["Sample:BirthDate"] ?? throw new InvalidOperationException("Sample:BirthDate not configured.");
string serialNumber = config["Sample:SerialNumber"] ?? throw new InvalidOperationException("Sample:SerialNumber not configured.");

var birthDate = DateOnly.Parse(birthDateRaw, CultureInfo.InvariantCulture);

Console.WriteLine("=== SabtAhval SDK Consumer Sample ===");
Console.WriteLine();

// --- GetPersonInformation ---
Console.WriteLine($"[1] GetPersonInformationAsync  NationalCode={nationalCode}  BirthDate={birthDate}");

SabtAhvalResponse<PersonInformation> personResponse = await client.GetPersonInformationAsync(nationalCode, birthDate);

if (personResponse.IsSuccess)
{
    PersonInformation p = personResponse.Data!;
    Console.WriteLine("    SUCCESS");
    Console.WriteLine($"    Name       : {p.FirstName} {p.LastName}");
    Console.WriteLine($"    FatherName : {p.FatherName}");
    Console.WriteLine($"    BCNumber   : {p.BCNumber}");
    Console.WriteLine($"    Gender     : {(p.Gender == 1 ? "Male" : "Female")}");
    Console.WriteLine($"    IsDead     : {p.IsDead}");
    Console.WriteLine($"    BirthDate  : {p.BirthDateJalali}");
    Console.WriteLine($"    Serial     : {p.SerialNumber}");
}
else
{
    Console.WriteLine($"    FAILURE  [{personResponse.ErrorCode}] {personResponse.ErrorMessage}");
}

Console.WriteLine();

// --- GetPersonImage ---
Console.WriteLine($"[2] GetPersonImageAsync  NationalCode={nationalCode}  SerialNumber={serialNumber}");

SabtAhvalResponse<byte[]> imageResponse = await client.GetPersonImageAsync(nationalCode, serialNumber);

if (imageResponse.IsSuccess)
{
    byte[] imageBytes = imageResponse.Data!;
    string outputPath = Path.Combine(AppContext.BaseDirectory, "person_image.jpg");
    await File.WriteAllBytesAsync(outputPath, imageBytes);
    Console.WriteLine($"    SUCCESS  {imageBytes.Length} bytes saved to {outputPath}");
}
else
{
    Console.WriteLine($"    FAILURE  [{imageResponse.ErrorCode}] {imageResponse.ErrorMessage}");
}

Console.WriteLine();
Console.WriteLine("Done.");
