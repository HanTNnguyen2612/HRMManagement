using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BusinessObjects.Migrations
{
    /// <inheritdoc />
    public partial class Initiate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Salary = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CompanyId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Companies_CompanyId",
                        column: x => x.CompanyId,
                        principalTable: "Companies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Companies",
                columns: new[] { "Id", "Address", "IsDeleted", "Name" },
                values: new object[,]
                {
                    { 1, "Hanoi", false, "Alpha Corp" },
                    { 2, "Ho Chi Minh", false, "Beta Ltd" },
                    { 3, "Da Nang", false, "Gamma Co" },
                    { 4, "Hai Phong", false, "Delta Inc" },
                    { 5, "Can Tho", false, "Epsilon LLC" }
                });

            migrationBuilder.InsertData(
                table: "Employees",
                columns: new[] { "Id", "CompanyId", "Email", "FullName", "IsDeleted", "Salary" },
                values: new object[,]
                {
                    { 1, 1, "employee11@company1.com", "Employee 1-1", false, 1500m },
                    { 2, 1, "employee12@company1.com", "Employee 1-2", false, 2000m },
                    { 3, 1, "employee13@company1.com", "Employee 1-3", false, 2500m },
                    { 4, 1, "employee14@company1.com", "Employee 1-4", false, 3000m },
                    { 5, 1, "employee15@company1.com", "Employee 1-5", false, 3500m },
                    { 6, 1, "employee16@company1.com", "Employee 1-6", false, 4000m },
                    { 7, 2, "employee21@company2.com", "Employee 2-1", false, 1500m },
                    { 8, 2, "employee22@company2.com", "Employee 2-2", false, 2000m },
                    { 9, 2, "employee23@company2.com", "Employee 2-3", false, 2500m },
                    { 10, 2, "employee24@company2.com", "Employee 2-4", false, 3000m },
                    { 11, 2, "employee25@company2.com", "Employee 2-5", false, 3500m },
                    { 12, 2, "employee26@company2.com", "Employee 2-6", false, 4000m },
                    { 13, 3, "employee31@company3.com", "Employee 3-1", false, 1500m },
                    { 14, 3, "employee32@company3.com", "Employee 3-2", false, 2000m },
                    { 15, 3, "employee33@company3.com", "Employee 3-3", false, 2500m },
                    { 16, 3, "employee34@company3.com", "Employee 3-4", false, 3000m },
                    { 17, 3, "employee35@company3.com", "Employee 3-5", false, 3500m },
                    { 18, 3, "employee36@company3.com", "Employee 3-6", false, 4000m },
                    { 19, 4, "employee41@company4.com", "Employee 4-1", false, 1500m },
                    { 20, 4, "employee42@company4.com", "Employee 4-2", false, 2000m },
                    { 21, 4, "employee43@company4.com", "Employee 4-3", false, 2500m },
                    { 22, 4, "employee44@company4.com", "Employee 4-4", false, 3000m },
                    { 23, 4, "employee45@company4.com", "Employee 4-5", false, 3500m },
                    { 24, 4, "employee46@company4.com", "Employee 4-6", false, 4000m },
                    { 25, 5, "employee51@company5.com", "Employee 5-1", false, 1500m },
                    { 26, 5, "employee52@company5.com", "Employee 5-2", false, 2000m },
                    { 27, 5, "employee53@company5.com", "Employee 5-3", false, 2500m },
                    { 28, 5, "employee54@company5.com", "Employee 5-4", false, 3000m },
                    { 29, 5, "employee55@company5.com", "Employee 5-5", false, 3500m },
                    { 30, 5, "employee56@company5.com", "Employee 5-6", false, 4000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_CompanyId",
                table: "Employees",
                column: "CompanyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Companies");
        }
    }
}
