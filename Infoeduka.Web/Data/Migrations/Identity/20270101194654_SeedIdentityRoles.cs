using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infoeduka.Web.Data.Migrations.Identity;

public partial class _20270101194654_SeedIdentityRoles : Migration
{
    private const string AdministratorRoleId = "d37fc189-e752-4b79-9c2a-a8934e863e02";
    private const string PredavacRoleId = "4cb27dd2-5d60-4992-b950-1d1b99a87947";

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "Name", "NormalizedName" },
            values: new object[,]
            {
                { AdministratorRoleId, "Administrator", "ADMINISTRATOR" },
                { PredavacRoleId, "Predavač", "PREDAVAČ" }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: AdministratorRoleId);

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: PredavacRoleId);
    }
}