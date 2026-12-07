using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Menu.Migrations;

/// <inheritdoc />
public partial class _20261207222749_initialSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Food",
            columns: table => new
            {
                FoodId = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Recipe = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Food", x => x.FoodId);
            });

        migrationBuilder.CreateTable(
            name: "Ingrident",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                UnitOfMeasurement = table.Column<string>(type: "text", nullable: false),
                Amount = table.Column<double>(type: "double precision", nullable: false),
                FoodId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Ingrident", x => x.Id);
                table.ForeignKey(
                    name: "FK_Ingrident_Food_FoodId",
                    column: x => x.FoodId,
                    principalTable: "Food",
                    principalColumn: "FoodId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Ingrident_FoodId",
            table: "Ingrident",
            column: "FoodId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Ingrident");

        migrationBuilder.DropTable(
            name: "Food");
    }
}
