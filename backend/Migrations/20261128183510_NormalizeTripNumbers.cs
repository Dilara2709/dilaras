
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    public partial class NormalizeTripNumbers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                UPDATE trips
                SET number = 'MIG-' || id::text;
            ");

            migrationBuilder.Sql(@"
                UPDATE trips
                SET number = 'П-' ||
                    lpad(id::text, GREATEST(4, length(id::text)), '0');
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Старые номера не восстанавливаются.
            // Данные поездок сохраняются.
        }
    }
}
