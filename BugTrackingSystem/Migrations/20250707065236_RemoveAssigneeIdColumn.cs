using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BugTrackingSystem.Migrations
{
    /// <inheritdoc />
    public partial class RemoveAssigneeIdColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bugs_Users_AssigneeId",
                table: "Bugs");

            migrationBuilder.DropForeignKey(
                name: "FK_Bugs_Users_ReporterId",
                table: "Bugs");

            migrationBuilder.DropIndex(
                name: "IX_Bugs_AssigneeId",
                table: "Bugs");

            migrationBuilder.DropColumn(
                name: "AssigneeId",
                table: "Bugs");

            migrationBuilder.CreateIndex(
                name: "IX_Bugs_AssignedToUserId",
                table: "Bugs",
                column: "AssignedToUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bugs_Users_AssignedToUserId",
                table: "Bugs",
                column: "AssignedToUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bugs_Users_ReporterId",
                table: "Bugs",
                column: "ReporterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bugs_Users_AssignedToUserId",
                table: "Bugs");

            migrationBuilder.DropForeignKey(
                name: "FK_Bugs_Users_ReporterId",
                table: "Bugs");

            migrationBuilder.DropIndex(
                name: "IX_Bugs_AssignedToUserId",
                table: "Bugs");

            migrationBuilder.AddColumn<int>(
                name: "AssigneeId",
                table: "Bugs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bugs_AssigneeId",
                table: "Bugs",
                column: "AssigneeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bugs_Users_AssigneeId",
                table: "Bugs",
                column: "AssigneeId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bugs_Users_ReporterId",
                table: "Bugs",
                column: "ReporterId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
