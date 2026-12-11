using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hotel.FrontOffice.Data.Migrations
{
    /// <inheritdoc />
    public partial class LinkChambreType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdTypeChambre",
                table: "Chambres",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Chambres_IdTypeChambre",
                table: "Chambres",
                column: "IdTypeChambre");

            migrationBuilder.AddForeignKey(
                name: "FK_Chambres_TypesChambres_IdTypeChambre",
                table: "Chambres",
                column: "IdTypeChambre",
                principalTable: "TypesChambres",
                principalColumn: "IdTypeChambre",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Chambres_TypesChambres_IdTypeChambre",
                table: "Chambres");

            migrationBuilder.DropIndex(
                name: "IX_Chambres_IdTypeChambre",
                table: "Chambres");

            migrationBuilder.DropColumn(
                name: "IdTypeChambre",
                table: "Chambres");
        }
    }
}
