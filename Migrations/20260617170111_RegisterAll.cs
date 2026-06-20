using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SymphonyLimitedE_project.Migrations
{
    /// <inheritdoc />
    public partial class RegisterAll : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VerificationToken",
                table: "RegisterUser",
                newName: "ResetPasswordOTP");

            migrationBuilder.RenameColumn(
                name: "ResetPasswordToken",
                table: "RegisterUser",
                newName: "EmailOTP");

            migrationBuilder.AddColumn<DateTime>(
                name: "OTPExpiry",
                table: "RegisterUser",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResetPasswordOTPExpiry",
                table: "RegisterUser",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OTPExpiry",
                table: "RegisterUser");

            migrationBuilder.DropColumn(
                name: "ResetPasswordOTPExpiry",
                table: "RegisterUser");

            migrationBuilder.RenameColumn(
                name: "ResetPasswordOTP",
                table: "RegisterUser",
                newName: "VerificationToken");

            migrationBuilder.RenameColumn(
                name: "EmailOTP",
                table: "RegisterUser",
                newName: "ResetPasswordToken");
        }
    }
}
