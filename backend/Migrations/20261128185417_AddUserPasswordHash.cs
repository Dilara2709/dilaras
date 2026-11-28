using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace backend.Migrations
{
    public partial class AddUserPasswordHash : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "password_hash",
                table: "users",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE users
                SET password_hash = CASE login
                    WHEN 'ivan_p' THEN
                        'AQAAAAIAAYagAAAAEIcmV9MJFEEY6t3/QWXweXP0BUO52SZp/5uMmq9+xwwWeZ4zlTsZJ3zL1H5OwdTfKQ=='
                    WHEN 'petrova_a' THEN
                        'AQAAAAIAAYagAAAAEHqlJBS1GAxFhI53B6MhnqN8i7aBVcCwaowXHOh3LRv8vNXx9llp05CxrmEkrlouuw=='
                    WHEN 'sidorov_k' THEN
                        'AQAAAAIAAYagAAAAEH/xFICwJ19jULToasvxxQMUvJGEXe7/tgAnWfurxJK3wQshpPzJtwL9X+6lN6SS9A=='
                    WHEN 'admin' THEN
                        'AQAAAAIAAYagAAAAEBQhgd/pyQNAzm6iQE2HYcyVmSKKbyT1kvGSWMHT0JOEbUM+aFR2LqfQ/uVth5Odjw=='
                    ELSE password_hash
                END;
            ");

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "users",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldNullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "password_hash",
                table: "users");
        }
    }
}