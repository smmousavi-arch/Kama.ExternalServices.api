using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Kama.ExternalService.Module.BankAccountManagement.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class InitialBankAccountManagement : Migration
{
    private static readonly string[] LegalIdShebaIdColumns = ["LegalId", "ShebaId"];
    private static readonly string[] NationalIdShebaIdColumns = ["NationalId", "ShebaId"];

    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "CentralBank");

        migrationBuilder.CreateTable(
            name: "ShebaInquiries",
            schema: "CentralBank",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                NationalId = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                LegalId = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                ShebaId = table.Column<string>(type: "nvarchar(26)", maxLength: 26, nullable: false),
                AccountOwnerType = table.Column<int>(type: "int", nullable: false),
                IsValid = table.Column<bool>(type: "bit", nullable: false),
                XTraceId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                InquiryDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                LastRefreshDate = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShebaInquiries", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ShebaInquiries_InquiryDate",
            schema: "CentralBank",
            table: "ShebaInquiries",
            column: "InquiryDate");

        migrationBuilder.CreateIndex(
            name: "IX_ShebaInquiries_LegalId_ShebaId",
            schema: "CentralBank",
            table: "ShebaInquiries",
            columns: LegalIdShebaIdColumns);

        migrationBuilder.CreateIndex(
            name: "IX_ShebaInquiries_NationalId_ShebaId",
            schema: "CentralBank",
            table: "ShebaInquiries",
            columns: NationalIdShebaIdColumns);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ShebaInquiries",
            schema: "CentralBank");
    }
}
