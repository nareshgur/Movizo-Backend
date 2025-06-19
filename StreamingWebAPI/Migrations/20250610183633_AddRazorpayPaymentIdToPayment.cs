using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StreamingWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddRazorpayPaymentIdToPayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "userId",
                table: "Verifications",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "RazorpayPaymentId",
                table: "Payments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Verifications_userId",
                table: "Verifications",
                column: "userId");

            migrationBuilder.AddForeignKey(
                name: "FK_Verifications_AspNetUsers_userId",
                table: "Verifications",
                column: "userId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Verifications_AspNetUsers_userId",
                table: "Verifications");

            migrationBuilder.DropIndex(
                name: "IX_Verifications_userId",
                table: "Verifications");

            migrationBuilder.DropColumn(
                name: "RazorpayPaymentId",
                table: "Payments");

            migrationBuilder.AlterColumn<string>(
                name: "userId",
                table: "Verifications",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");
        }
    }
}
