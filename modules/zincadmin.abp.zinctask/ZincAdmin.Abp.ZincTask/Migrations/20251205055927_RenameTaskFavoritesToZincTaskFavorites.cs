using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ZincAdmin.Abp.ZincTask.Migrations
{
    /// <inheritdoc />
    public partial class RenameTaskFavoritesToZincTaskFavorites : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpTaskFavorites",
                table: "AbpTaskFavorites");

            migrationBuilder.RenameTable(
                name: "AbpTaskFavorites",
                newName: "AbpZincTaskFavorites");

            migrationBuilder.RenameIndex(
                name: "IX_AbpTaskFavorites_UserId_TaskId",
                table: "AbpZincTaskFavorites",
                newName: "IX_AbpZincTaskFavorites_UserId_TaskId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpZincTaskFavorites",
                table: "AbpZincTaskFavorites",
                columns: new[] { "UserId", "TaskId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_AbpZincTaskFavorites",
                table: "AbpZincTaskFavorites");

            migrationBuilder.RenameTable(
                name: "AbpZincTaskFavorites",
                newName: "AbpTaskFavorites");

            migrationBuilder.RenameIndex(
                name: "IX_AbpZincTaskFavorites_UserId_TaskId",
                table: "AbpTaskFavorites",
                newName: "IX_AbpTaskFavorites_UserId_TaskId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AbpTaskFavorites",
                table: "AbpTaskFavorites",
                columns: new[] { "UserId", "TaskId" });
        }
    }
}
