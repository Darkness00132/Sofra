using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sofra.Infrastructure.Persistent.Migrations;

public partial class AddRestaurantImage : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ImagePublicId",
            table: "Restaurants",
            type: "nvarchar(max)",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ImageUrl",
            table: "Restaurants",
            type: "nvarchar(max)",
            nullable: true);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "ImagePublicId", table: "Restaurants");

        migrationBuilder.DropColumn(name: "ImageUrl", table: "Restaurants");
    }
}


