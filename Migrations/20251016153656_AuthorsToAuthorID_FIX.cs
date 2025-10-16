using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Horj_Elisabetta_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class AuthorsToAuthorID_FIX : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AuthorsID",      
                table: "Book",         
                newName: "AuthorID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AuthorID",       
                table: "Book",
                newName: "AuthorsID");
        }
    }
}
