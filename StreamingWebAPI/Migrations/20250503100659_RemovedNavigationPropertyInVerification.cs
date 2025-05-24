using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StreamingWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class RemovedNavigationPropertyInVerification : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Verifications_AspNetUsers_ApplicationUserId",
                table: "Verifications");

            migrationBuilder.DropIndex(
                name: "IX_Verifications_ApplicationUserId",
                table: "Verifications");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Verifications");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Verifications",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Verifications_ApplicationUserId",
                table: "Verifications",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Verifications_AspNetUsers_ApplicationUserId",
                table: "Verifications",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
