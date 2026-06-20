using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SymphonyLimitedE_project.Migrations
{
    /// <inheritdoc />
    public partial class RegisterUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsEmailVerified",
                table: "RegisterUser",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ResetPasswordToken",
                table: "RegisterUser",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerificationToken",
                table: "RegisterUser",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsEmailVerified",
                table: "RegisterUser");

            migrationBuilder.DropColumn(
                name: "ResetPasswordToken",
                table: "RegisterUser");

            migrationBuilder.DropColumn(
                name: "VerificationToken",
                table: "RegisterUser");
        }
    }
}
