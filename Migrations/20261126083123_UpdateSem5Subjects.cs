using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentAttendanceSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSem5Subjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 1,
                columns: new[] { "SubjectCode", "SubjectName" },
                values: new object[] { "5SEM-DAA", "DAA" });

            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 2,
                columns: new[] { "SubjectCode", "SubjectName" },
                values: new object[] { "5SEM-NET", ".NET" });

            migrationBuilder.InsertData(
                table: "Subjects",
                columns: new[] { "SubjectId", "SubjectCode", "SubjectName" },
                values: new object[,]
                {
                    { 3, "5SEM-OST", "OST" },
                    { 4, "5SEM-CCE", "CCE" },
                    { 5, "5SEM-FM", "FM" },
                    { 6, "5SEM-AI", "AI" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 1,
                columns: new[] { "SubjectCode", "SubjectName" },
                values: new object[] { "01CE1523", ".NET Technologies" });

            migrationBuilder.UpdateData(
                table: "Subjects",
                keyColumn: "SubjectId",
                keyValue: 2,
                columns: new[] { "SubjectCode", "SubjectName" },
                values: new object[] { "01CE1501", "Computer Networks" });
        }
    }
}
