using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PAW_PROJECT.Migrations
{
    /// <inheritdoc />
    public partial class EcosistemUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "Ecosisteme",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ecosisteme_UserId",
                table: "Ecosisteme",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ecosisteme_AspNetUsers_UserId",
                table: "Ecosisteme",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ecosisteme_AspNetUsers_UserId",
                table: "Ecosisteme");

            migrationBuilder.DropIndex(
                name: "IX_Ecosisteme_UserId",
                table: "Ecosisteme");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Ecosisteme");
        }
    }
}
