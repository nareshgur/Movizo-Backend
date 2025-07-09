using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StreamingWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddContentResolutionURLS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "VideoUrl",
                table: "Contents",
                newName: "VideoUrl720");

            migrationBuilder.AddColumn<string>(
                name: "VideoUrl1080",
                table: "Contents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VideoUrl480",
                table: "Contents",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "VideoUrl1080",
                table: "Contents");

            migrationBuilder.DropColumn(
                name: "VideoUrl480",
                table: "Contents");

            migrationBuilder.RenameColumn(
                name: "VideoUrl720",
                table: "Contents",
                newName: "VideoUrl");
        }
    }
}
