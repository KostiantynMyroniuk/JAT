using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JAT.API.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UserIdForEntitiesMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tags_Name",
                schema: "jat",
                table: "Tags");

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                schema: "jat",
                table: "Tags",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                schema: "jat",
                table: "ResumeFiles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                schema: "jat",
                table: "JobApplications",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_Tags_UserId",
                schema: "jat",
                table: "Tags",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_UserId_Name",
                schema: "jat",
                table: "Tags",
                columns: new[] { "UserId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ResumeFiles_UserId",
                schema: "jat",
                table: "ResumeFiles",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_JobApplications_UserId",
                schema: "jat",
                table: "JobApplications",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Tags_UserId",
                schema: "jat",
                table: "Tags");

            migrationBuilder.DropIndex(
                name: "IX_Tags_UserId_Name",
                schema: "jat",
                table: "Tags");

            migrationBuilder.DropIndex(
                name: "IX_ResumeFiles_UserId",
                schema: "jat",
                table: "ResumeFiles");

            migrationBuilder.DropIndex(
                name: "IX_JobApplications_UserId",
                schema: "jat",
                table: "JobApplications");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "jat",
                table: "Tags");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "jat",
                table: "ResumeFiles");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "jat",
                table: "JobApplications");

            migrationBuilder.CreateIndex(
                name: "IX_Tags_Name",
                schema: "jat",
                table: "Tags",
                column: "Name",
                unique: true);
        }
    }
}
