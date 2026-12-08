using Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

[DbContext(typeof(ApiDbContext))]
[Migration("20261208100000_AddDirectMessages")]
public partial class AddDirectMessages : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "DirectMessages",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SenderUserId = table.Column<int>(type: "integer", nullable: false),
                RecipientUserId = table.Column<int>(type: "integer", nullable: false),
                SenderName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                Content = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DirectMessages", x => x.Id);
                table.ForeignKey("FK_DirectMessages_Users_RecipientUserId", x => x.RecipientUserId, "Users", "Id", onDelete: ReferentialAction.Restrict);
                table.ForeignKey("FK_DirectMessages_Users_SenderUserId", x => x.SenderUserId, "Users", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_DirectMessages_RecipientUserId_SenderUserId_CreatedAt",
            table: "DirectMessages",
            columns: new[] { "RecipientUserId", "SenderUserId", "CreatedAt" });

        migrationBuilder.CreateIndex(
            name: "IX_DirectMessages_SenderUserId_RecipientUserId_CreatedAt",
            table: "DirectMessages",
            columns: new[] { "SenderUserId", "RecipientUserId", "CreatedAt" });
    }

    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropTable(name: "DirectMessages");
}
