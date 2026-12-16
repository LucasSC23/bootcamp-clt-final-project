using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace BootcampCLT.Infrastructure.Persistence.Migrations;

// Índice funcional y parcial, administrado por SQL porque EF no modela expresiones de índice.
[DbContext(typeof(InventoryDbContext))]
[Migration("20261216000000_UniqueActiveProductName")]
public sealed class UniqueActiveProductName : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("""CREATE UNIQUE INDEX "UX_Products_ActiveName" ON "Products" (lower(btrim("Name"))) WHERE "IsActive";""");

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("""DROP INDEX "UX_Products_ActiveName";""");
}
