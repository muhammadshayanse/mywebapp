using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace mywebapp.Migrations;

/// <inheritdoc />
public partial class _20261220141318_RenameUsersNameToUsername : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Name",
            table: "Users",
            newName: "Username");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "Username",
            table: "Users",
            newName: "Name");
    }
}
