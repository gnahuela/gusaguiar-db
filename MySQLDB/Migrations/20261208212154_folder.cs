using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MySQLDB.Migrations
{
    /// <inheritdoc />
    public partial class folder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CardsJson",
                table: "OracleReading",
                type: "json",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExtraJson",
                table: "OracleReading",
                type: "json",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Folder",
                table: "OracleReading",
                type: "varchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Topic",
                table: "OracleReading",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CardsJson",
                table: "OracleReading");

            migrationBuilder.DropColumn(
                name: "ExtraJson",
                table: "OracleReading");

            migrationBuilder.DropColumn(
                name: "Folder",
                table: "OracleReading");

            migrationBuilder.DropColumn(
                name: "Topic",
                table: "OracleReading");
        }
    }
}
