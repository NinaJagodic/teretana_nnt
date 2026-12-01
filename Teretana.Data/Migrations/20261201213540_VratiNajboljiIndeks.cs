using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Teretana.Data.Migrations
{
    /// <inheritdoc />
    public partial class VratiNajboljiIndeks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Uplate_Datum_Status_Incl",
                table: "Uplate");

            migrationBuilder.CreateIndex(
                name: "IX_Uplate_Status_Datum_Incl",
                table: "Uplate",
                columns: new[] { "Status", "Datum" })
                .Annotation("SqlServer:Include", new[] { "ClanId", "Iznos" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Uplate_Status_Datum_Incl",
                table: "Uplate");

            migrationBuilder.CreateIndex(
                name: "IX_Uplate_Datum_Status_Incl",
                table: "Uplate",
                columns: new[] { "Datum", "Status" })
                .Annotation("SqlServer:Include", new[] { "ClanId", "Iznos" });
        }
    }
}
