using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ABP.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddCommerceDescription : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Commerces",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Commerces");
        }
    }
}
