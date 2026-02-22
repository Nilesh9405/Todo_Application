using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyTodo_Application.Migrations
{
    /// <inheritdoc />
    public partial class Ini : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Todo_Tasks_Todo_ListViewModel_Todo_ListViewModelId",
                table: "Todo_Tasks");

            migrationBuilder.DropTable(
                name: "Todo_ListViewModel");

            migrationBuilder.DropIndex(
                name: "IX_Todo_Tasks_Todo_ListViewModelId",
                table: "Todo_Tasks");

            migrationBuilder.DropColumn(
                name: "Todo_ListViewModelId",
                table: "Todo_Tasks");

            migrationBuilder.CreateTable(
                name: "Statuss",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Statuss", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Statuss");

            migrationBuilder.AddColumn<int>(
                name: "Todo_ListViewModelId",
                table: "Todo_Tasks",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Todo_ListViewModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Todo_ListViewModel", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Todo_Tasks_Todo_ListViewModelId",
                table: "Todo_Tasks",
                column: "Todo_ListViewModelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Todo_Tasks_Todo_ListViewModel_Todo_ListViewModelId",
                table: "Todo_Tasks",
                column: "Todo_ListViewModelId",
                principalTable: "Todo_ListViewModel",
                principalColumn: "Id");
        }
    }
}
