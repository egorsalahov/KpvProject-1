using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyCompany.Migrations
{
    /// <inheritdoc />
    public partial class newHashh : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "38b2591d-6a4e-4f32-8497-7f918c5e3204",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEN8+GACl9spOBeXaYYpNOkl8/xFhecgmjFzFv4hXynLC3QNbMAKeHvLOaywIrBaUmA==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "38b2591d-6a4e-4f32-8497-7f918c5e3204",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJ6T/N6l6U9Lp29f9G0K6zK8z1S0vY/JpW5/9x4y5w==");
        }
    }
}
