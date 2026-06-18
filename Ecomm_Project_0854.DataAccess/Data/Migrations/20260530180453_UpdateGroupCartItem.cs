using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecomm_Project_0854.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class UpdateGroupCartItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "GroupCartItems",
                type: "nvarchar(450)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_GroupCartItems_UserId",
                table: "GroupCartItems",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_GroupCartItems_AspNetUsers_UserId",
                table: "GroupCartItems",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GroupCartItems_AspNetUsers_UserId",
                table: "GroupCartItems");

            migrationBuilder.DropIndex(
                name: "IX_GroupCartItems_UserId",
                table: "GroupCartItems");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "GroupCartItems",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldNullable: true);
        }
    }
}
