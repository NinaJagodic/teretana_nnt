using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Teretana.Data.Migrations
{
    /// <inheritdoc />
    public partial class IndeksSaInclude : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Uplate_Status_Datum",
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
                name: "IX_Uplate_Status_Datum",
                table: "Uplate",
                columns: new[] { "Status", "Datum" });
        }
    }
}
