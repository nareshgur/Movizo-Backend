using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StreamingWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class addedthePlanIdinPaymentModelforDynamicPlanselection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PlanId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlanId",
                table: "Payments");
        }
    }
}
