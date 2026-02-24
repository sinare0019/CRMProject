using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CRM.DA.Migrations
{
    /// <inheritdoc />
    public partial class changetbls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Leads_CurrentStatus",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "CurrentStatus",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "ActionType",
                table: "ActionHistories");

            migrationBuilder.DropColumn(
                name: "PerformedBy",
                table: "ActionHistories");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Leads",
                newName: "UpdateDate");

            migrationBuilder.RenameColumn(
                name: "ActionTime",
                table: "ActionHistories",
                newName: "UpdateDate");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "Leads",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDelete",
                table: "Leads",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MobileNumber",
                table: "Leads",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Leads",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "OldValue",
                table: "ActionHistories",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "NewValue",
                table: "ActionHistories",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreateDate",
                table: "ActionHistories",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "IsDelete",
                table: "ActionHistories",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "IsDelete",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "MobileNumber",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Leads");

            migrationBuilder.DropColumn(
                name: "CreateDate",
                table: "ActionHistories");

            migrationBuilder.DropColumn(
                name: "IsDelete",
                table: "ActionHistories");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "Leads",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "UpdateDate",
                table: "ActionHistories",
                newName: "ActionTime");

            migrationBuilder.AddColumn<string>(
                name: "CurrentStatus",
                table: "Leads",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "OldValue",
                table: "ActionHistories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "NewValue",
                table: "ActionHistories",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ActionType",
                table: "ActionHistories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PerformedBy",
                table: "ActionHistories",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Leads_CurrentStatus",
                table: "Leads",
                column: "CurrentStatus");
        }
    }
}
