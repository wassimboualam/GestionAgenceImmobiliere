using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionAgenceImmobiliere.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Biens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ville = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Surface = table.Column<float>(type: "real", nullable: false),
                    Loyer = table.Column<float>(type: "real", nullable: false),
                    Charges = table.Column<float>(type: "real", nullable: false),
                    IsDisponible = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    Etage = table.Column<int>(type: "int", nullable: true),
                    Chambres = table.Column<int>(type: "int", nullable: true),
                    Salons = table.Column<int>(type: "int", nullable: true),
                    Bathrooms = table.Column<int>(type: "int", nullable: true),
                    HasAscenseur = table.Column<bool>(type: "bit", nullable: true),
                    HasBalcon = table.Column<bool>(type: "bit", nullable: true),
                    HasParking = table.Column<bool>(type: "bit", nullable: true),
                    Studio_Etage = table.Column<int>(type: "int", nullable: true),
                    HasKitchenette = table.Column<bool>(type: "bit", nullable: true),
                    BathroomIsPrivate = table.Column<bool>(type: "bit", nullable: true),
                    Villa_Chambres = table.Column<int>(type: "int", nullable: true),
                    Villa_Salons = table.Column<int>(type: "int", nullable: true),
                    Villa_Bathrooms = table.Column<int>(type: "int", nullable: true),
                    Etages = table.Column<int>(type: "int", nullable: true),
                    HasJardin = table.Column<bool>(type: "bit", nullable: true),
                    HasPiscine = table.Column<bool>(type: "bit", nullable: true),
                    HasGarage = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Biens", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Locataires",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CIN = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telephone = table.Column<float>(type: "real", nullable: false),
                    Email = table.Column<float>(type: "real", nullable: false),
                    Profession = table.Column<float>(type: "real", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Locataires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Contrats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateDebut = table.Column<DateOnly>(type: "date", nullable: false),
                    DateFin = table.Column<DateOnly>(type: "date", nullable: false),
                    LoyerApplique = table.Column<float>(type: "real", nullable: false),
                    BienId = table.Column<int>(type: "int", nullable: false),
                    LocataireId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contrats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Contrats_Biens_BienId",
                        column: x => x.BienId,
                        principalTable: "Biens",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Contrats_Locataires_LocataireId",
                        column: x => x.LocataireId,
                        principalTable: "Locataires",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Paiements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DatePaiement = table.Column<DateOnly>(type: "date", nullable: false),
                    Mois = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Montant = table.Column<int>(type: "int", nullable: false),
                    ContratId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paiements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paiements_Contrats_ContratId",
                        column: x => x.ContratId,
                        principalTable: "Contrats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Contrats_BienId",
                table: "Contrats",
                column: "BienId");

            migrationBuilder.CreateIndex(
                name: "IX_Contrats_LocataireId",
                table: "Contrats",
                column: "LocataireId");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_ContratId",
                table: "Paiements",
                column: "ContratId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Paiements");

            migrationBuilder.DropTable(
                name: "Contrats");

            migrationBuilder.DropTable(
                name: "Biens");

            migrationBuilder.DropTable(
                name: "Locataires");
        }
    }
}
