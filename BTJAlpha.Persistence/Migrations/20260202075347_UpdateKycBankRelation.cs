using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BTJAlpha.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateKycBankRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Banks_KYCs_KycId",
                table: "Banks");

            migrationBuilder.DropIndex(
                name: "IX_Banks_KycId",
                table: "Banks");

            migrationBuilder.DropColumn(
                name: "KycId",
                table: "Banks");

            migrationBuilder.AddColumn<Guid>(
                name: "BankId",
                table: "KYCs",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_KYCs_BankId",
                table: "KYCs",
                column: "BankId");

            migrationBuilder.AddForeignKey(
                name: "FK_KYCs_Banks_BankId",
                table: "KYCs",
                column: "BankId",
                principalTable: "Banks",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KYCs_Banks_BankId",
                table: "KYCs");

            migrationBuilder.DropIndex(
                name: "IX_KYCs_BankId",
                table: "KYCs");

            migrationBuilder.DropColumn(
                name: "BankId",
                table: "KYCs");

            migrationBuilder.AddColumn<Guid>(
                name: "KycId",
                table: "Banks",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Banks_KycId",
                table: "Banks",
                column: "KycId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Banks_KYCs_KycId",
                table: "Banks",
                column: "KycId",
                principalTable: "KYCs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
