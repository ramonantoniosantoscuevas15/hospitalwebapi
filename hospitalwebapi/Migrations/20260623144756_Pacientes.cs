using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hospitalwebapi.Migrations
{
    /// <inheritdoc />
    public partial class Pacientes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pacientes",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nombre = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    fechanacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    cedula = table.Column<double>(type: "float", nullable: false),
                    correo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    genero = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    telefono = table.Column<double>(type: "float", nullable: false),
                    direccion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sangre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    estado = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    hospital = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    nombredoctor = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    motivo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    alergias = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    notasmedicas = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    nombrecontacto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    telefonocontacto = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pacientes", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pacientes");
        }
    }
}
