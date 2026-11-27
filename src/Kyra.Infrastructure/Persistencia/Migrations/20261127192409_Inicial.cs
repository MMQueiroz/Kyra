using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

namespace Kyra.Infrastructure.Persistencia.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:PostgresExtension:postgis", ",,");

            migrationBuilder.CreateTable(
                name: "marmitarias",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    cnpj = table.Column<string>(type: "character(14)", fixedLength: true, maxLength: 14, nullable: false),
                    nome_fantasia = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    razao_social = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    contato_nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    contato_telefone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    contato_email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    endereco = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    localizacao = table.Column<Point>(type: "geography (point, 4326)", nullable: true),
                    tipo_venda = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    preco_medio_marmita = table.Column<decimal>(type: "numeric(12,4)", precision: 12, scale: 4, nullable: false),
                    custo_embalagem_atual = table.Column<decimal>(type: "numeric(12,4)", precision: 12, scale: 4, nullable: false),
                    dias_entrega_potes = table.Column<int>(type: "integer", nullable: false),
                    janela_recebimento_inicio = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    janela_recebimento_fim = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                    ativa = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_marmitarias", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_marmitarias_cnpj",
                table: "marmitarias",
                column: "cnpj",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "marmitarias");
        }
    }
}
