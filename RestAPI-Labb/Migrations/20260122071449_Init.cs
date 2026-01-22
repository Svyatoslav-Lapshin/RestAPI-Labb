using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestAPI_Labb.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Interest",
                columns: table => new
                {
                    InterestID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Interest", x => x.InterestID);
                });

            migrationBuilder.CreateTable(
                name: "Person",
                columns: table => new
                {
                    PersonID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonFirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PersonLastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Person", x => x.PersonID);
                });

            migrationBuilder.CreateTable(
                name: "PersonInterest",
                columns: table => new
                {
                    PersonInterestID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonID = table.Column<int>(type: "int", nullable: false),
                    InterestID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonInterest", x => x.PersonInterestID);
                    table.ForeignKey(
                        name: "FK_PersonInterest_Interest_InterestID",
                        column: x => x.InterestID,
                        principalTable: "Interest",
                        principalColumn: "InterestID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonInterest_Person_PersonID",
                        column: x => x.PersonID,
                        principalTable: "Person",
                        principalColumn: "PersonID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonInterestLink",
                columns: table => new
                {
                    PeronInterestLinkID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: false),
                    PersonInterestID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonInterestLink", x => x.PeronInterestLinkID);
                    table.ForeignKey(
                        name: "FK_PersonInterestLink_PersonInterest_PersonInterestID",
                        column: x => x.PersonInterestID,
                        principalTable: "PersonInterest",
                        principalColumn: "PersonInterestID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Interest",
                columns: new[] { "InterestID", "Description", "Title" },
                values: new object[,]
                {
                    { 1, "Taking photos with camera", "Photography" },
                    { 2, "Writing code and building apps", "Programming" },
                    { 3, "Training and healthy lifestyle", "Fitness" },
                    { 4, "Cooking food and recipes", "Cooking" },
                    { 5, "Playing and studying chess", "Chess" }
                });

            migrationBuilder.InsertData(
                table: "Person",
                columns: new[] { "PersonID", "Email", "PersonFirstName", "PersonLastName", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "anna@gmail.com", "Anna", "Karlsson", "0701111111" },
                    { 2, "erik@test.se", "Erik", "Svensson", "0702222222" },
                    { 3, "maria@hotmail.com", "Maria", "Nilsson", "0703333333" },
                    { 4, "oskar@outlook.com", "Oskar", "Johansson", "0704444444" },
                    { 5, "sara@linberg.test.se", "Sara", "Lindberg", "0705555555" }
                });

            migrationBuilder.InsertData(
                table: "PersonInterest",
                columns: new[] { "PersonInterestID", "InterestID", "PersonID" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 2 },
                    { 3, 3, 3 },
                    { 4, 4, 4 },
                    { 5, 5, 5 }
                });

            migrationBuilder.InsertData(
                table: "PersonInterestLink",
                columns: new[] { "PeronInterestLinkID", "PersonInterestID", "Url" },
                values: new object[,]
                {
                    { 1, 1, "https://example.com/photo" },
                    { 2, 2, "https://learn.microsoft.com/dotnet/" },
                    { 3, 3, "https://example.com/fitness" },
                    { 4, 4, "https://example.com/cooking" },
                    { 5, 5, "https://www.chess.com/" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonInterest_InterestID",
                table: "PersonInterest",
                column: "InterestID");

            migrationBuilder.CreateIndex(
                name: "IX_PersonInterest_PersonID_InterestID",
                table: "PersonInterest",
                columns: new[] { "PersonID", "InterestID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PersonInterestLink_PersonInterestID_Url",
                table: "PersonInterestLink",
                columns: new[] { "PersonInterestID", "Url" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonInterestLink");

            migrationBuilder.DropTable(
                name: "PersonInterest");

            migrationBuilder.DropTable(
                name: "Interest");

            migrationBuilder.DropTable(
                name: "Person");
        }
    }
}
