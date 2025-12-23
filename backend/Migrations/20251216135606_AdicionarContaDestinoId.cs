using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiBanco.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarContaDestinoId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_transacoes_contas_ContaId",
                table: "transacoes");

            migrationBuilder.AddColumn<int>(
                name: "ContaDestinoId",
                table: "transacoes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_transacoes_ContaDestinoId",
                table: "transacoes",
                column: "ContaDestinoId");

            migrationBuilder.AddForeignKey(
                name: "FK_transacoes_contas_ContaDestinoId",
                table: "transacoes",
                column: "ContaDestinoId",
                principalTable: "contas",
                principalColumn: "ContaId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_transacoes_contas_ContaId",
                table: "transacoes",
                column: "ContaId",
                principalTable: "contas",
                principalColumn: "ContaId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_transacoes_contas_ContaDestinoId",
                table: "transacoes");

            migrationBuilder.DropForeignKey(
                name: "FK_transacoes_contas_ContaId",
                table: "transacoes");

            migrationBuilder.DropIndex(
                name: "IX_transacoes_ContaDestinoId",
                table: "transacoes");

            migrationBuilder.DropColumn(
                name: "ContaDestinoId",
                table: "transacoes");

            migrationBuilder.AddForeignKey(
                name: "FK_transacoes_contas_ContaId",
                table: "transacoes",
                column: "ContaId",
                principalTable: "contas",
                principalColumn: "ContaId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
