using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FirstExamSimulation.Migrations
{
    /// <inheritdoc />
    public partial class MistakeFixed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImagePatch",
                table: "Products",
                newName: "ImagePath");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImagePath",
                table: "Products",
                newName: "ImagePatch");
        }
    }
}
