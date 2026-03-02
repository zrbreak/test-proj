using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VideoGameCatalog.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VideoGames",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Publisher = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VideoGames", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "VideoGames",
                columns: new[] { "Id", "Genre", "Price", "Publisher", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, "Action-Adventure", 59.99m, "Nintendo", 2017, "The Legend of Zelda: Breath of the Wild" },
                    { 2, "Action-Adventure", 59.99m, "Rockstar Games", 2018, "Red Dead Redemption 2" },
                    { 3, "RPG", 39.99m, "CD Projekt", 2015, "The Witcher 3: Wild Hunt" },
                    { 4, "Action RPG", 59.99m, "FromSoftware", 2016, "Dark Souls III" },
                    { 5, "Sandbox", 26.95m, "Mojang", 2011, "Minecraft" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VideoGames");
        }
    }
}
