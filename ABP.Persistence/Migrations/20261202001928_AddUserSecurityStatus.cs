using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ABP.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddUserSecurityStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsAdministrativelyDisabled",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsPasswordRecoveryPending",
                table: "AspNetUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsAdministrativelyDisabled",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "IsPasswordRecoveryPending",
                table: "AspNetUsers");
        }
    }
}
