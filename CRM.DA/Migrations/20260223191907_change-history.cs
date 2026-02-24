using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM.DA.Migrations
{
    /// <inheritdoc />
    public partial class changehistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OldValue",
                table: "ActionHistories",
                newName: "OldStatus");

            migrationBuilder.RenameColumn(
                name: "NewValue",
                table: "ActionHistories",
                newName: "NewStatus");

            migrationBuilder.AlterColumn<int>(
                name: "Source",
                table: "Leads",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "OldStatus",
                table: "ActionHistories",
                newName: "OldValue");

            migrationBuilder.RenameColumn(
                name: "NewStatus",
                table: "ActionHistories",
                newName: "NewValue");

            migrationBuilder.AlterColumn<string>(
                name: "Source",
                table: "Leads",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
