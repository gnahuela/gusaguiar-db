using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace MySQLDB.Migrations
{
    /// <inheritdoc />
    public partial class forum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ForumTopic",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "varchar(180)", maxLength: 180, nullable: false),
                    Content = table.Column<string>(type: "TEXT", nullable: false),
                    Category = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false, defaultValue: "General"),
                    ContextType = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false, defaultValue: "general"),
                    ContextId = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    ContextLabel = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: true),
                    ContextMeta = table.Column<string>(type: "JSON", nullable: true),
                    Upvotes = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    Downvotes = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    IsHidden = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTime>(type: "DATETIME", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "DATETIME", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP"),
                    DeletedAt = table.Column<DateTime>(type: "DATETIME", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForumTopic", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ForumTopic_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ForumTopicImage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ForumTopicId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    SortOrder = table.Column<sbyte>(type: "TINYINT", nullable: false, defaultValue: (sbyte)0),
                    CreatedAt = table.Column<DateTime>(type: "DATETIME", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "DATETIME", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "DATETIME", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForumTopicImage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ForumTopicImage_ForumTopic_ForumTopicId",
                        column: x => x.ForumTopicId,
                        principalTable: "ForumTopic",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ForumTopicKeyword",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ForumTopicId = table.Column<int>(type: "int", nullable: false),
                    Keyword = table.Column<string>(type: "varchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForumTopicKeyword", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ForumTopicKeyword_ForumTopic_ForumTopicId",
                        column: x => x.ForumTopicId,
                        principalTable: "ForumTopic",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "ForumTopicVote",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    ForumTopicId = table.Column<int>(type: "int", nullable: false),
                    VoteType = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "DATETIME", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    UpdatedAt = table.Column<DateTime>(type: "DATETIME", nullable: true),
                    DeletedAt = table.Column<DateTime>(type: "DATETIME", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ForumTopicVote", x => x.Id);
                    table.CheckConstraint("chk_forum_vote_type", "`VoteType` IN (-1, 1)");
                    table.ForeignKey(
                        name: "FK_ForumTopicVote_ForumTopic_ForumTopicId",
                        column: x => x.ForumTopicId,
                        principalTable: "ForumTopic",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ForumTopicVote_User_UserId",
                        column: x => x.UserId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "idx_comment_thread_deleted",
                table: "Comment",
                columns: new[] { "ThreadId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "idx_forum_category",
                table: "ForumTopic",
                columns: new[] { "Category", "IsDeleted", "IsHidden" });

            migrationBuilder.CreateIndex(
                name: "idx_forum_context",
                table: "ForumTopic",
                columns: new[] { "ContextType", "ContextId", "IsDeleted" });

            migrationBuilder.CreateIndex(
                name: "idx_forum_created",
                table: "ForumTopic",
                column: "CreatedAt",
                descending: new bool[0]);

            migrationBuilder.CreateIndex(
                name: "IX_ForumTopic_UserId",
                table: "ForumTopic",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumTopicImage_ForumTopicId",
                table: "ForumTopicImage",
                column: "ForumTopicId");

            migrationBuilder.CreateIndex(
                name: "idx_forum_keyword",
                table: "ForumTopicKeyword",
                column: "Keyword");

            migrationBuilder.CreateIndex(
                name: "IX_ForumTopicKeyword_ForumTopicId",
                table: "ForumTopicKeyword",
                column: "ForumTopicId");

            migrationBuilder.CreateIndex(
                name: "IX_ForumTopicVote_ForumTopicId",
                table: "ForumTopicVote",
                column: "ForumTopicId");

            migrationBuilder.CreateIndex(
                name: "uq_user_topic_vote",
                table: "ForumTopicVote",
                columns: new[] { "UserId", "ForumTopicId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ForumTopicImage");

            migrationBuilder.DropTable(
                name: "ForumTopicKeyword");

            migrationBuilder.DropTable(
                name: "ForumTopicVote");

            migrationBuilder.DropTable(
                name: "ForumTopic");

            migrationBuilder.DropIndex(
                name: "idx_comment_thread_deleted",
                table: "Comment");
        }
    }
}
