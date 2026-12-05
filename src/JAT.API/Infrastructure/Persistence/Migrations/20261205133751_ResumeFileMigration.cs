using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JAT.API.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ResumeFileMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ResumeFiles",
                schema: "jat",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    JobApplicationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OriginalName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    StorageName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Size = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ResumeFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ResumeFiles_JobApplications_JobApplicationId",
                        column: x => x.JobApplicationId,
                        principalSchema: "jat",
                        principalTable: "JobApplications",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ResumeFiles_JobApplicationId",
                schema: "jat",
                table: "ResumeFiles",
                column: "JobApplicationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResumeFiles_StorageName",
                schema: "jat",
                table: "ResumeFiles",
                column: "StorageName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ResumeFiles",
                schema: "jat");
        }
    }
}
