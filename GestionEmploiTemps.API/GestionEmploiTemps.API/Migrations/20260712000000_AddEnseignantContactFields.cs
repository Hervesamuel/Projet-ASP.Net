using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionEmploiTemps.API.Migrations
{
    /// <inheritdoc />
    public partial class AddEnseignantContactFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Prenom",
                table: "Enseignants",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Enseignants",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telephone",
                table: "Enseignants",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Prenom",
                table: "Enseignants");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Enseignants");

            migrationBuilder.DropColumn(
                name: "Telephone",
                table: "Enseignants");
        }
    }
}
