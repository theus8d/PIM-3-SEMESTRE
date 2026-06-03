using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PetConexaoAPI.Migrations
{
    /// <summary>
    /// Migration: Adiciona tabela LibrasVideos para suporte a acessibilidade LIBRAS
    /// Data: 2026-03-21
    /// </summary>
    public partial class AddLibrasVideosTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LibrasVideos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    
                    Pagina = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    
                    Titulo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    
                    CaminhoVideo = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    
                    Descricao = table.Column<string>(type: "varchar(1000)", maxLength: 1000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    
                    Ordem = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    
                    Ativo = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    
                    CriadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    
                    AtualizadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LibrasVideos", x => x.Id);
                },
                comment: "Tabela para armazenar vídeos em LIBRAS para acessibilidade")
                .Annotation("MySql:CharSet", "utf8mb4");

            // Criar índices para performance
            migrationBuilder.CreateIndex(
                name: "IX_LibrasVideos_Pagina",
                table: "LibrasVideos",
                column: "Pagina");

            migrationBuilder.CreateIndex(
                name: "IX_LibrasVideos_Pagina_Ativo_Ordem",
                table: "LibrasVideos",
                columns: new[] { "Pagina", "Ativo", "Ordem" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "LibrasVideos");
        }
    }
}
