using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp5.Migrations
{
    /// <inheritdoc />
    public partial class AddingAssociates : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(table: "Associates",
    columns: new[] { "Id", "AssociateName" },
    values: new object[,]
    {
        { 1, "James" },
        { 2, "Jim" },
        { 3, "Jeff" }
    });

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name:"Associates");
        }
    }
}
