using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventBooker.Data.Migrations
{
    /// <inheritdoc />
    public partial class ThirdCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Event_Register_RegisterId",
                table: "Event");

            migrationBuilder.DropIndex(
                name: "IX_Event_RegisterId",
                table: "Event");

            migrationBuilder.DropColumn(
                name: "RegisterId",
                table: "Event");

            migrationBuilder.AddColumn<int>(
                name: "EventId",
                table: "Register",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Register_EventId",
                table: "Register",
                column: "EventId");

            migrationBuilder.AddForeignKey(
                name: "FK_Register_Event_EventId",
                table: "Register",
                column: "EventId",
                principalTable: "Event",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Register_Event_EventId",
                table: "Register");

            migrationBuilder.DropIndex(
                name: "IX_Register_EventId",
                table: "Register");

            migrationBuilder.DropColumn(
                name: "EventId",
                table: "Register");

            migrationBuilder.AddColumn<int>(
                name: "RegisterId",
                table: "Event",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Event_RegisterId",
                table: "Event",
                column: "RegisterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Event_Register_RegisterId",
                table: "Event",
                column: "RegisterId",
                principalTable: "Register",
                principalColumn: "Id");
        }
    }
}
