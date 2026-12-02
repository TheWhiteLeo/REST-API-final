using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "games",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                attributes = table.Column<string>(type: "jsonb", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_games", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "genres",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_genres", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "game_images",
            columns: table => new
            {
                id = table.Column<Guid>(type: "uuid", nullable: false),
                original_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                game_id = table.Column<Guid>(type: "uuid", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_game_images", x => x.id);
                table.ForeignKey(
                    name: "fk_game_images_games_game_id",
                    column: x => x.game_id,
                    principalTable: "games",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "game_genres",
            columns: table => new
            {
                game_id = table.Column<Guid>(type: "uuid", nullable: false),
                genre_id = table.Column<Guid>(type: "uuid", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_game_genres", x => new { x.game_id, x.genre_id });
                table.ForeignKey(
                    name: "fk_game_genres_games_game_id",
                    column: x => x.game_id,
                    principalTable: "games",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_game_genres_genres_genre_id",
                    column: x => x.genre_id,
                    principalTable: "genres",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "ix_game_genres_genre_id",
            table: "game_genres",
            column: "genre_id");

        migrationBuilder.CreateIndex(
            name: "ix_game_images_game_id",
            table: "game_images",
            column: "game_id");

        migrationBuilder.CreateIndex(
            name: "ix_games_title",
            table: "games",
            column: "title",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_genres_name",
            table: "genres",
            column: "name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "game_genres");

        migrationBuilder.DropTable(
            name: "game_images");

        migrationBuilder.DropTable(
            name: "genres");

        migrationBuilder.DropTable(
            name: "games");
    }
}
