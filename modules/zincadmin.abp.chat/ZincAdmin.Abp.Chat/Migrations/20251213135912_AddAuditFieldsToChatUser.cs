using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZincAdmin.Abp.Chat.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditFieldsToChatUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreationTime",
                table: "ChatUsers",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatorId",
                table: "ChatUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DeleterId",
                table: "ChatUsers",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeletionTime",
                table: "ChatUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "ChatUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastModificationTime",
                table: "ChatUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LastModifierId",
                table: "ChatUsers",
                type: "uniqueidentifier",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreationTime",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "CreatorId",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "DeleterId",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "DeletionTime",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "LastModificationTime",
                table: "ChatUsers");

            migrationBuilder.DropColumn(
                name: "LastModifierId",
                table: "ChatUsers");
        }
    }
}
