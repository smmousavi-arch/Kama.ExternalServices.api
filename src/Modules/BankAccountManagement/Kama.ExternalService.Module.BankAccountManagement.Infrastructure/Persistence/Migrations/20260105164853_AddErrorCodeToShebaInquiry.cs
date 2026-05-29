using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kama.ExternalService.Module.BankAccountManagement.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddErrorCodeToShebaInquiry : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "ErrorCode",
            schema: "CentralBank",
            table: "ShebaInquiries",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ErrorDescription",
            schema: "CentralBank",
            table: "ShebaInquiries",
            type: "nvarchar(max)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ErrorCode",
            schema: "CentralBank",
            table: "ShebaInquiries");

        migrationBuilder.DropColumn(
            name: "ErrorDescription",
            schema: "CentralBank",
            table: "ShebaInquiries");
    }
}
