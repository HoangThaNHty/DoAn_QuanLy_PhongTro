using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLPhongTro.Migrations
{
    /// <inheritdoc />
    public partial class AddNoteToInvoice : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "Invoices",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Note",
                table: "Invoices");
        }
    }
}
