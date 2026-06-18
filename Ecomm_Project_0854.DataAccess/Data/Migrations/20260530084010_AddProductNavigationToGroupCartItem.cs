using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecomm_Project_0854.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddProductNavigationToGroupCartItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_GroupCartItems_ProductId",
                table: "GroupCartItems",
                column: "ProductId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupCartItems_Products_ProductId",
                table: "GroupCartItems",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupCartItems_Products_ProductId",
                table: "GroupCartItems");

            migrationBuilder.DropIndex(
                name: "IX_GroupCartItems_ProductId",
                table: "GroupCartItems");
        }
    }
}
