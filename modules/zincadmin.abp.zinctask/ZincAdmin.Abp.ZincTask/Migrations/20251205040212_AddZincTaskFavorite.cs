using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZincAdmin.Abp.ZincTask.Migrations
{
    /// <inheritdoc />
    public partial class AddZincTaskFavorite : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AbpTaskFavorites",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TaskId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreationTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbpTaskFavorites", x => new { x.UserId, x.TaskId });
                });

            migrationBuilder.CreateIndex(
                name: "IX_AbpTaskFavorites_UserId_TaskId",
                table: "AbpTaskFavorites",
                columns: new[] { "UserId", "TaskId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AbpTaskFavorites");
        }
    }
}
