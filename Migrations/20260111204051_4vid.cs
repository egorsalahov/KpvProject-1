using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyCompany.Migrations
{
    /// <inheritdoc />
    public partial class _4vid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "38b2591d-6a4e-4f32-8497-7f918c5e3204",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEKoVKVVj5Nx24c3MwdGYPGVVoSDvQtZA2pnVDj/psmGyXMoJR/yrtBqiBcoKyn4/WA==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "38b2591d-6a4e-4f32-8497-7f918c5e3204",
                column: "PasswordHash",
                value: "HASH");
        }
    }
}
