using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UserManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Forename = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Surname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "Forename", "IsActive", "Surname" },
                values: new object[,]
                {
                    { 1L, "ploew@example.com", "Peter", true, "Loew" },
                    { 2L, "bfgates@example.com", "Benjamin Franklin", true, "Gates" },
                    { 3L, "ctroy@example.com", "Castor", false, "Troy" },
                    { 4L, "mraines@example.com", "Memphis", true, "Raines" },
                    { 5L, "sgodspeed@example.com", "Stanley", true, "Goodspeed" },
                    { 6L, "himcdunnough@example.com", "H.I.", true, "McDunnough" },
                    { 7L, "cpoe@example.com", "Cameron", false, "Poe" },
                    { 8L, "emalus@example.com", "Edward", false, "Malus" },
                    { 9L, "dmacready@example.com", "Damon", false, "Macready" },
                    { 10L, "jblaze@example.com", "Johnny", true, "Blaze" },
                    { 11L, "rfeld@example.com", "Robin", true, "Feld" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
