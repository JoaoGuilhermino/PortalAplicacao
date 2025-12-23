using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PortalAplicacao.Migrations
{
    /// <inheritdoc />
    public partial class terceira : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EMAIL",
                table: "Fornecedor",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SENHA",
                table: "Fornecedor",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EMAIL",
                table: "Empresa",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SENHA",
                table: "Empresa",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EMAIL",
                table: "Fornecedor");

            migrationBuilder.DropColumn(
                name: "SENHA",
                table: "Fornecedor");

            migrationBuilder.DropColumn(
                name: "EMAIL",
                table: "Empresa");

            migrationBuilder.DropColumn(
                name: "SENHA",
                table: "Empresa");
        }
    }
}
