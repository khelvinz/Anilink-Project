using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ENTPROG_FINALSPROJECT.Migrations
{
    /// <inheritdoc />
    public partial class LinkRoleEntitiesToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Farmers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Couriers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Buyers",
                type: "nvarchar(450)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Farmers_ApplicationUserId",
                table: "Farmers",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Couriers_ApplicationUserId",
                table: "Couriers",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Buyers_ApplicationUserId",
                table: "Buyers",
                column: "ApplicationUserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Buyers_AspNetUsers_ApplicationUserId",
                table: "Buyers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Couriers_AspNetUsers_ApplicationUserId",
                table: "Couriers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Farmers_AspNetUsers_ApplicationUserId",
                table: "Farmers",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Buyers_AspNetUsers_ApplicationUserId",
                table: "Buyers");

            migrationBuilder.DropForeignKey(
                name: "FK_Couriers_AspNetUsers_ApplicationUserId",
                table: "Couriers");

            migrationBuilder.DropForeignKey(
                name: "FK_Farmers_AspNetUsers_ApplicationUserId",
                table: "Farmers");

            migrationBuilder.DropIndex(
                name: "IX_Farmers_ApplicationUserId",
                table: "Farmers");

            migrationBuilder.DropIndex(
                name: "IX_Couriers_ApplicationUserId",
                table: "Couriers");

            migrationBuilder.DropIndex(
                name: "IX_Buyers_ApplicationUserId",
                table: "Buyers");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Farmers");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Couriers");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Buyers");
        }
    }
}
