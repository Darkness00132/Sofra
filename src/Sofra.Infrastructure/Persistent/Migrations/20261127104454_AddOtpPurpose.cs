using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sofra.Infrastructure.Persistent.Migrations;

public partial class AddOtpPurpose : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Purpose",
            table: "PasswordResetOtps",
            type: "nvarchar(32)",
            maxLength: 32,
            nullable: false,
            defaultValue: "");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Purpose", table: "PasswordResetOtps");
    }
}


