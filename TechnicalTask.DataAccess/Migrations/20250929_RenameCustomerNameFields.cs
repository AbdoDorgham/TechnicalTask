using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TechnicalTask.DataAccess.Migrations
{
    public partial class RenameCustomerNameFields : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the FirstName column
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Customers");

            // Drop the LastName column
            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Customers");

            // Add the new FullName column
            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "Customers",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Drop the FullName column
            migrationBuilder.DropColumn(
                name: "FullName",
                table: "Customers");

            // Restore the FirstName column
            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Customers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            // Restore the LastName column
            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Customers",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);
        }
    }
}
