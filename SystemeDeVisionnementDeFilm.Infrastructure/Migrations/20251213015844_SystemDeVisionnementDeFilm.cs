using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SystemeDeVisionnementDeFilm.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SystemDeVisionnementDeFilm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AbonnementPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    nom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    prixMensuel = table.Column<double>(type: "float", nullable: false),
                    limiteAppareil = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbonnementPlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    nom = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Films",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    titre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    synopsis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    duree = table.Column<int>(type: "int", nullable: false),
                    prixm = table.Column<double>(type: "float", nullable: false),
                    motsCles = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    statut = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Films", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "personnes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    pays = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    typePersonne = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_personnes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Session",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    dateConnexion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    dateDeconnexion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Session", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "utilisateurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nomUsager = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    motDePasse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    nom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    prenom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    adresse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    telephone = table.Column<int>(type: "int", nullable: true),
                    adresseCourriel = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    accepterNotification = table.Column<bool>(type: "bit", nullable: true),
                    languePrefere = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_utilisateurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BandeAnnonce",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    nom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FilmId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BandeAnnonce", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BandeAnnonce_Films_FilmId",
                        column: x => x.FilmId,
                        principalTable: "Films",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CategorieFilm",
                columns: table => new
                {
                    CategorieId = table.Column<int>(type: "int", nullable: false),
                    FilmId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategorieFilm", x => new { x.CategorieId, x.FilmId });
                    table.ForeignKey(
                        name: "FK_CategorieFilm_Categories_CategorieId",
                        column: x => x.CategorieId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategorieFilm_Films_FilmId",
                        column: x => x.FilmId,
                        principalTable: "Films",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "FilmPersonne",
                columns: table => new
                {
                    FilmsId = table.Column<int>(type: "int", nullable: false),
                    PersonneId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FilmPersonne", x => new { x.FilmsId, x.PersonneId });
                    table.ForeignKey(
                        name: "FK_FilmPersonne_Films_FilmsId",
                        column: x => x.FilmsId,
                        principalTable: "Films",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FilmPersonne_personnes_PersonneId",
                        column: x => x.PersonneId,
                        principalTable: "personnes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CategorieMembre",
                columns: table => new
                {
                    CategorieId = table.Column<int>(type: "int", nullable: false),
                    MembreId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategorieMembre", x => new { x.CategorieId, x.MembreId });
                    table.ForeignKey(
                        name: "FK_CategorieMembre_Categories_CategorieId",
                        column: x => x.CategorieId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CategorieMembre_utilisateurs_MembreId",
                        column: x => x.MembreId,
                        principalTable: "utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comptes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    solde = table.Column<double>(type: "float", nullable: false),
                    membreId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comptes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comptes_utilisateurs_membreId",
                        column: x => x.membreId,
                        principalTable: "utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Prix = table.Column<double>(type: "float", nullable: false),
                    MontantTaxe = table.Column<double>(type: "float", nullable: false),
                    SessionId = table.Column<int>(type: "int", nullable: true),
                    MembreId = table.Column<int>(type: "int", nullable: true),
                    Discriminator = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    valideDepuis = table.Column<DateTime>(type: "datetime2", nullable: true),
                    valideJusqua = table.Column<DateTime>(type: "datetime2", nullable: true),
                    renouvellementAuto = table.Column<bool>(type: "bit", nullable: true),
                    AbonnementPlanId = table.Column<int>(type: "int", nullable: true),
                    Approvisionnement_CompteId = table.Column<int>(type: "int", nullable: true),
                    CompteId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_transactions_AbonnementPlans_AbonnementPlanId",
                        column: x => x.AbonnementPlanId,
                        principalTable: "AbonnementPlans",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_transactions_Comptes_Approvisionnement_CompteId",
                        column: x => x.Approvisionnement_CompteId,
                        principalTable: "Comptes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_transactions_Comptes_CompteId",
                        column: x => x.CompteId,
                        principalTable: "Comptes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_transactions_Session_SessionId",
                        column: x => x.SessionId,
                        principalTable: "Session",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_transactions_utilisateurs_MembreId",
                        column: x => x.MembreId,
                        principalTable: "utilisateurs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_BandeAnnonce_FilmId",
                table: "BandeAnnonce",
                column: "FilmId");

            migrationBuilder.CreateIndex(
                name: "IX_CategorieFilm_FilmId",
                table: "CategorieFilm",
                column: "FilmId");

            migrationBuilder.CreateIndex(
                name: "IX_CategorieMembre_MembreId",
                table: "CategorieMembre",
                column: "MembreId");

            migrationBuilder.CreateIndex(
                name: "IX_Comptes_membreId",
                table: "Comptes",
                column: "membreId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FilmPersonne_PersonneId",
                table: "FilmPersonne",
                column: "PersonneId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_AbonnementPlanId",
                table: "transactions",
                column: "AbonnementPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_Approvisionnement_CompteId",
                table: "transactions",
                column: "Approvisionnement_CompteId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_CompteId",
                table: "transactions",
                column: "CompteId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_MembreId",
                table: "transactions",
                column: "MembreId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_SessionId",
                table: "transactions",
                column: "SessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BandeAnnonce");

            migrationBuilder.DropTable(
                name: "CategorieFilm");

            migrationBuilder.DropTable(
                name: "CategorieMembre");

            migrationBuilder.DropTable(
                name: "FilmPersonne");

            migrationBuilder.DropTable(
                name: "transactions");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Films");

            migrationBuilder.DropTable(
                name: "personnes");

            migrationBuilder.DropTable(
                name: "AbonnementPlans");

            migrationBuilder.DropTable(
                name: "Comptes");

            migrationBuilder.DropTable(
                name: "Session");

            migrationBuilder.DropTable(
                name: "utilisateurs");
        }
    }
}
