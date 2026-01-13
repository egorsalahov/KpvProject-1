using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyCompany.Migrations
{
    /// <inheritdoc />
    public partial class _init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "fdsfdsfsdafdsafsd", "fsdlfsodfjskdlflsajflsd" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "fdsfdsfsdafdsafsd");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "fsdlfsodfjskdlflsajflsd");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "f7d2a9b4-8c31-4e2b-a519-0f6d7e2c8a41", "6ac343b0-00ef-4a1c-8f64-68daaca77b5b", "admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "38b2591d-6a4e-4f32-8497-7f918c5e3204", 0, "08beacc0-38dd-42a9-82c1-c3706a0cf19e", "admin@admin.ru", true, false, null, "admin@admin.ru", "ADMIN", "AQAAAAIAAYagAAAAEKG59vgeYEcfD8U2JlL6YLtZkKzLFslDVshcThxZ1G/QYVpqlhZrjN9ME1cM0JEh7Q==", null, true, "", false, "admin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "f7d2a9b4-8c31-4e2b-a519-0f6d7e2c8a41", "38b2591d-6a4e-4f32-8497-7f918c5e3204" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "f7d2a9b4-8c31-4e2b-a519-0f6d7e2c8a41", "38b2591d-6a4e-4f32-8497-7f918c5e3204" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "f7d2a9b4-8c31-4e2b-a519-0f6d7e2c8a41");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "38b2591d-6a4e-4f32-8497-7f918c5e3204");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "fdsfdsfsdafdsafsd", "6ac343b0-00ef-4a1c-8f64-68daaca77b5b", "admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "fsdlfsodfjskdlflsajflsd", 0, "08beacc0-38dd-42a9-82c1-c3706a0cf19e", "admin@admin.ru", true, false, null, "admin@admin.ru", "ADMIN", "AQAAAAIAAYagAAAAEJ9x+6uL9L/S5hU6ZzM2vLpXoX9j7B0y+K1vH5z6", null, true, "STATIC_STAMP_123", false, "admin" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "fdsfdsfsdafdsafsd", "fsdlfsodfjskdlflsajflsd" });
        }
    }
}
