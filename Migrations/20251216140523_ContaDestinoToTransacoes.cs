using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApiBanco.Migrations
{
    /// <inheritdoc />
    public partial class ContaDestinoToTransacoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "ContaDestinoId",
                table: "transacoes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remover a FK
            migrationBuilder.DropForeignKey(
                name: "FK_transacoes_contas_ContaDestinoId",
                table: "transacoes");

            // Voltar a coluna para não nullable
            migrationBuilder.AlterColumn<int>(
                name: "ContaDestinoId",
                table: "transacoes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
