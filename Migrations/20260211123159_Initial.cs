using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyTodo_Application.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubTasks_Todo_Task_TaskId",
                table: "SubTasks");

            migrationBuilder.DropForeignKey(
                name: "FK_Todo_Task_Todo_List_TaskId",
                table: "Todo_Task");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Todo_Task",
                table: "Todo_Task");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Todo_List",
                table: "Todo_List");

            migrationBuilder.RenameTable(
                name: "Todo_Task",
                newName: "Todo_Tasks");

            migrationBuilder.RenameTable(
                name: "Todo_List",
                newName: "todo_Lists");

            migrationBuilder.AddColumn<int>(
                name: "Todo_ListViewModelId",
                table: "Todo_Tasks",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Todo_Tasks",
                table: "Todo_Tasks",
                column: "TaskId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_todo_Lists",
                table: "todo_Lists",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Todo_ListViewModel",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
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
                name: "FK_SubTasks_Todo_Tasks_TaskId",
                table: "SubTasks",
                column: "TaskId",
                principalTable: "Todo_Tasks",
                principalColumn: "TaskId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Todo_Tasks_Todo_ListViewModel_Todo_ListViewModelId",
                table: "Todo_Tasks",
                column: "Todo_ListViewModelId",
                principalTable: "Todo_ListViewModel",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Todo_Tasks_todo_Lists_TaskId",
                table: "Todo_Tasks",
                column: "TaskId",
                principalTable: "todo_Lists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SubTasks_Todo_Tasks_TaskId",
                table: "SubTasks");

            migrationBuilder.DropForeignKey(
                name: "FK_Todo_Tasks_Todo_ListViewModel_Todo_ListViewModelId",
                table: "Todo_Tasks");

            migrationBuilder.DropForeignKey(
                name: "FK_Todo_Tasks_todo_Lists_TaskId",
                table: "Todo_Tasks");

            migrationBuilder.DropTable(
                name: "Todo_ListViewModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Todo_Tasks",
                table: "Todo_Tasks");

            migrationBuilder.DropIndex(
                name: "IX_Todo_Tasks_Todo_ListViewModelId",
                table: "Todo_Tasks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_todo_Lists",
                table: "todo_Lists");

            migrationBuilder.DropColumn(
                name: "Todo_ListViewModelId",
                table: "Todo_Tasks");

            migrationBuilder.RenameTable(
                name: "Todo_Tasks",
                newName: "Todo_Task");

            migrationBuilder.RenameTable(
                name: "todo_Lists",
                newName: "Todo_List");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Todo_Task",
                table: "Todo_Task",
                column: "TaskId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Todo_List",
                table: "Todo_List",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SubTasks_Todo_Task_TaskId",
                table: "SubTasks",
                column: "TaskId",
                principalTable: "Todo_Task",
                principalColumn: "TaskId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Todo_Task_Todo_List_TaskId",
                table: "Todo_Task",
                column: "TaskId",
                principalTable: "Todo_List",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
