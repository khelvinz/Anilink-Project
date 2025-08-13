using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ENTPROG_FINALSPROJECT.Migrations
{
    /// <inheritdoc />
    public partial class AddCourierAndReports : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CourierID",
                table: "Orders",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Courier",
                columns: table => new
                {
                    CourierID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactNumber = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courier", x => x.CourierID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CourierID",
                table: "Orders",
                column: "CourierID");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Courier_CourierID",
                table: "Orders",
                column: "CourierID",
                principalTable: "Courier",
                principalColumn: "CourierID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Courier_CourierID",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "Courier");

            migrationBuilder.DropIndex(
                name: "IX_Orders_CourierID",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "CourierID",
                table: "Orders");
        }
    }
}
