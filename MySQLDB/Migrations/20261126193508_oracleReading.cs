using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace MySQLDB.Migrations
{
    /// <inheritdoc />
    public partial class oracleReading : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OracleReading",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    UserName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false),
                    BirthDate = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true),
                    SpreadName = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    Lang = table.Column<string>(type: "varchar(5)", maxLength: 5, nullable: false),
                    OptionA = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    OptionB = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true),
                    PathAJson = table.Column<string>(type: "json", nullable: true),
                    PathBJson = table.Column<string>(type: "json", nullable: true),
                    AiReading = table.Column<string>(type: "longtext", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "DATETIME", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "DATETIME", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "DATETIME", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OracleReading", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OracleReading_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_OracleReading_UserId",
                table: "OracleReading",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OracleReading");
        }
    }
}
