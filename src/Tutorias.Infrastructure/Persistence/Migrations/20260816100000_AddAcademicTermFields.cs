using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Tutorias.Infrastructure.Persistence;

#nullable disable

namespace Tutorias.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260816100000_AddAcademicTermFields")]
public partial class AddAcademicTermFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "Anio",
            table: "Periodos",
            type: "INTEGER",
            nullable: false,
            defaultValue: 2026);

        migrationBuilder.AddColumn<int>(
            name: "Cuatrimestre",
            table: "Periodos",
            type: "INTEGER",
            nullable: false,
            defaultValue: 1);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Anio", table: "Periodos");
        migrationBuilder.DropColumn(name: "Cuatrimestre", table: "Periodos");
    }
}
