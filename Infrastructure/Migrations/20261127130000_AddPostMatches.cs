using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

[DbContext(typeof(ApiDbContext))]
[Migration("20261127130000_AddPostMatches")]
public partial class AddPostMatches : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PostMatches",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false).Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                LostPostId = table.Column<int>(type: "integer", nullable: false),
                FoundPostId = table.Column<int>(type: "integer", nullable: false),
                UserId = table.Column<int>(type: "integer", nullable: false),
                Distance = table.Column<double>(type: "double precision", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PostMatches", x => x.Id);
                table.ForeignKey("FK_PostMatches_Posts_FoundPostId", x => x.FoundPostId, "Posts", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_PostMatches_Posts_LostPostId", x => x.LostPostId, "Posts", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_PostMatches_Users_UserId", x => x.UserId, "Users", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(name: "IX_PostMatches_FoundPostId", table: "PostMatches", column: "FoundPostId");
        migrationBuilder.CreateIndex(name: "IX_PostMatches_LostPostId_FoundPostId", table: "PostMatches", columns: new[] { "LostPostId", "FoundPostId" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_PostMatches_UserId", table: "PostMatches", column: "UserId");
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable(name: "PostMatches");
}
