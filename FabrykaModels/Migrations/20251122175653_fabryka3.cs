using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FabrykaModels.Migrations
{
    /// <inheritdoc />
    public partial class fabryka3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Opis",
                table: "Maszyny",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Opis",
                table: "Maszyny");
        }
    }
}
