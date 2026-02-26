using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventBooker.Data.Migrations
{
    /// <inheritdoc />
    public partial class secondCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RegisterId",
                table: "Event",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Register",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Register", x => x.Id);
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Event_Register_RegisterId",
                table: "Event");

            migrationBuilder.DropTable(
                name: "Register");

            migrationBuilder.DropIndex(
                name: "IX_Event_RegisterId",
                table: "Event");

            migrationBuilder.DropColumn(
                name: "RegisterId",
                table: "Event");
        }
    }
}
