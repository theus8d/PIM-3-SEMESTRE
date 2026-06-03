using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace PetConexaoAPI.Migrations
{
    /// <summary>
    /// Migration: Adiciona Role-based access control e Account Lockout
    /// Data: 2026-03-21
    /// Objetivo: Implementar segurança com controle de acesso por roles e proteção contra força bruta
    /// </summary>
    public partial class AddRoleAndAccountLockout : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Adicionar coluna Role à tabela Usuarios
            migrationBuilder.AddColumn<string>(
                name: "Role",
                table: "Usuarios",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "User",
                comment: "Papel do usuário: Admin, Cuidador, User");

            // Adicionar coluna FailedLoginAttempts para proteção contra força bruta
            migrationBuilder.AddColumn<int>(
                name: "FailedLoginAttempts",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 0,
                comment: "Número de tentativas de login falhadas consecutivas");

            // Adicionar coluna LockedUntil para implementar account lockout
            migrationBuilder.AddColumn<DateTime>(
                name: "LockedUntil",
                table: "Usuarios",
                type: "datetime(6)",
                nullable: true,
                comment: "Data/hora até quando a conta está bloqueada após múltiplas tentativas");

            // Criar índice para queries rápidas de contas bloqueadas
            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Role",
                table: "Usuarios",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_LockedUntil",
                table: "Usuarios",
                column: "LockedUntil");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Role",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_LockedUntil",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "FailedLoginAttempts",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "LockedUntil",
                table: "Usuarios");
        }
    }
}
