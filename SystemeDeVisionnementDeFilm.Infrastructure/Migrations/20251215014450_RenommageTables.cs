using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemeDeVisionnementDeFilm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenommageTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategorieMembre_utilisateurs_MembreId",
                table: "CategorieMembre");

            migrationBuilder.DropForeignKey(
                name: "FK_Comptes_utilisateurs_membreId",
                table: "Comptes");

            migrationBuilder.DropForeignKey(
                name: "FK_FilmPersonne_personnes_PersonneId",
                table: "FilmPersonne");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_AbonnementPlans_AbonnementPlanId",
                table: "transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_Comptes_Approvisionnement_CompteId",
                table: "transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_Comptes_CompteId",
                table: "transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_Session_SessionId",
                table: "transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_utilisateurs_MembreId",
                table: "transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_utilisateurs",
                table: "utilisateurs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_transactions",
                table: "transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_personnes",
                table: "personnes");

            migrationBuilder.RenameTable(
                name: "utilisateurs",
                newName: "Utilisateurs");

            migrationBuilder.RenameTable(
                name: "transactions",
                newName: "Transactions");

            migrationBuilder.RenameTable(
                name: "personnes",
                newName: "Personnes");

            migrationBuilder.RenameIndex(
                name: "IX_transactions_SessionId",
                table: "Transactions",
                newName: "IX_Transactions_SessionId");

            migrationBuilder.RenameIndex(
                name: "IX_transactions_MembreId",
                table: "Transactions",
                newName: "IX_Transactions_MembreId");

            migrationBuilder.RenameIndex(
                name: "IX_transactions_CompteId",
                table: "Transactions",
                newName: "IX_Transactions_CompteId");

            migrationBuilder.RenameIndex(
                name: "IX_transactions_Approvisionnement_CompteId",
                table: "Transactions",
                newName: "IX_Transactions_Approvisionnement_CompteId");

            migrationBuilder.RenameIndex(
                name: "IX_transactions_AbonnementPlanId",
                table: "Transactions",
                newName: "IX_Transactions_AbonnementPlanId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Utilisateurs",
                table: "Utilisateurs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Personnes",
                table: "Personnes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CategorieMembre_Utilisateurs_MembreId",
                table: "CategorieMembre",
                column: "MembreId",
                principalTable: "Utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comptes_Utilisateurs_membreId",
                table: "Comptes",
                column: "membreId",
                principalTable: "Utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FilmPersonne_Personnes_PersonneId",
                table: "FilmPersonne",
                column: "PersonneId",
                principalTable: "Personnes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_AbonnementPlans_AbonnementPlanId",
                table: "Transactions",
                column: "AbonnementPlanId",
                principalTable: "AbonnementPlans",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Comptes_Approvisionnement_CompteId",
                table: "Transactions",
                column: "Approvisionnement_CompteId",
                principalTable: "Comptes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Comptes_CompteId",
                table: "Transactions",
                column: "CompteId",
                principalTable: "Comptes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Session_SessionId",
                table: "Transactions",
                column: "SessionId",
                principalTable: "Session",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_Utilisateurs_MembreId",
                table: "Transactions",
                column: "MembreId",
                principalTable: "Utilisateurs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategorieMembre_Utilisateurs_MembreId",
                table: "CategorieMembre");

            migrationBuilder.DropForeignKey(
                name: "FK_Comptes_Utilisateurs_membreId",
                table: "Comptes");

            migrationBuilder.DropForeignKey(
                name: "FK_FilmPersonne_Personnes_PersonneId",
                table: "FilmPersonne");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_AbonnementPlans_AbonnementPlanId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Comptes_Approvisionnement_CompteId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Comptes_CompteId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Session_SessionId",
                table: "Transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_Utilisateurs_MembreId",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Utilisateurs",
                table: "Utilisateurs");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Personnes",
                table: "Personnes");

            migrationBuilder.RenameTable(
                name: "Utilisateurs",
                newName: "utilisateurs");

            migrationBuilder.RenameTable(
                name: "Transactions",
                newName: "transactions");

            migrationBuilder.RenameTable(
                name: "Personnes",
                newName: "personnes");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_SessionId",
                table: "transactions",
                newName: "IX_transactions_SessionId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_MembreId",
                table: "transactions",
                newName: "IX_transactions_MembreId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_CompteId",
                table: "transactions",
                newName: "IX_transactions_CompteId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_Approvisionnement_CompteId",
                table: "transactions",
                newName: "IX_transactions_Approvisionnement_CompteId");

            migrationBuilder.RenameIndex(
                name: "IX_Transactions_AbonnementPlanId",
                table: "transactions",
                newName: "IX_transactions_AbonnementPlanId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_utilisateurs",
                table: "utilisateurs",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_transactions",
                table: "transactions",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_personnes",
                table: "personnes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CategorieMembre_utilisateurs_MembreId",
                table: "CategorieMembre",
                column: "MembreId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comptes_utilisateurs_membreId",
                table: "Comptes",
                column: "membreId",
                principalTable: "utilisateurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_FilmPersonne_personnes_PersonneId",
                table: "FilmPersonne",
                column: "PersonneId",
                principalTable: "personnes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_AbonnementPlans_AbonnementPlanId",
                table: "transactions",
                column: "AbonnementPlanId",
                principalTable: "AbonnementPlans",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_Comptes_Approvisionnement_CompteId",
                table: "transactions",
                column: "Approvisionnement_CompteId",
                principalTable: "Comptes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_Comptes_CompteId",
                table: "transactions",
                column: "CompteId",
                principalTable: "Comptes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_Session_SessionId",
                table: "transactions",
                column: "SessionId",
                principalTable: "Session",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_utilisateurs_MembreId",
                table: "transactions",
                column: "MembreId",
                principalTable: "utilisateurs",
                principalColumn: "Id");
        }
    }
}
