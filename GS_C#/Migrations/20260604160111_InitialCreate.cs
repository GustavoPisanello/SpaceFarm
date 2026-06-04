using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GS_C_.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TB_FARM",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    Name = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    Owner = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    AreaHec = table.Column<double>(type: "BINARY_DOUBLE", nullable: false),
                    Location = table.Column<string>(type: "NVARCHAR2(200)", maxLength: 200, nullable: false),
                    RegisterDate = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_FARM", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TB_SATELLITE",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    OrbitType = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    AltitudeKm = table.Column<double>(type: "BINARY_DOUBLE", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    RegisterCode = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    LaunchDate = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    Active = table.Column<bool>(type: "Number(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_SATELLITE", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TB_READING",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    FarmId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    SensorId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Value = table.Column<double>(type: "BINARY_DOUBLE", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    generatedAlert = table.Column<bool>(type: "Number(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_READING", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TB_READING_TB_FARM_FarmId",
                        column: x => x.FarmId,
                        principalTable: "TB_FARM",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TB_SENSOR",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    SensorType = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    MinLimit = table.Column<double>(type: "BINARY_DOUBLE", nullable: false),
                    MaxLimit = table.Column<double>(type: "BINARY_DOUBLE", nullable: false),
                    SatelliteId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Name = table.Column<string>(type: "NVARCHAR2(100)", maxLength: 100, nullable: false),
                    RegisterCode = table.Column<string>(type: "NVARCHAR2(50)", maxLength: 50, nullable: false),
                    LaunchDate = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    Active = table.Column<bool>(type: "Number(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_SENSOR", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TB_SENSOR_TB_SATELLITE_SatelliteId",
                        column: x => x.SatelliteId,
                        principalTable: "TB_SATELLITE",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TB_ALERT",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ReadingId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Message = table.Column<string>(type: "NVARCHAR2(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    isResolved = table.Column<bool>(type: "Number(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TB_ALERT", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TB_ALERT_TB_READING_ReadingId",
                        column: x => x.ReadingId,
                        principalTable: "TB_READING",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TB_ALERT_ReadingId",
                table: "TB_ALERT",
                column: "ReadingId");

            migrationBuilder.CreateIndex(
                name: "IX_TB_READING_FarmId",
                table: "TB_READING",
                column: "FarmId");

            migrationBuilder.CreateIndex(
                name: "IX_TB_SENSOR_SatelliteId",
                table: "TB_SENSOR",
                column: "SatelliteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TB_ALERT");

            migrationBuilder.DropTable(
                name: "TB_SENSOR");

            migrationBuilder.DropTable(
                name: "TB_READING");

            migrationBuilder.DropTable(
                name: "TB_SATELLITE");

            migrationBuilder.DropTable(
                name: "TB_FARM");
        }
    }
}
