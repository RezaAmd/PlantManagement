using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Media.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DropTemporaryUploadUploaderId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TemporaryUploads_UploaderId_ExpiresAt",
                schema: "media",
                table: "TemporaryUploads");

            migrationBuilder.DropColumn(
                name: "UploaderId",
                schema: "media",
                table: "TemporaryUploads");

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryUploads_MediaAssetId_ExpiresAt",
                schema: "media",
                table: "TemporaryUploads",
                columns: new[] { "MediaAssetId", "ExpiresAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TemporaryUploads_MediaAssetId_ExpiresAt",
                schema: "media",
                table: "TemporaryUploads");

            migrationBuilder.AddColumn<Guid>(
                name: "UploaderId",
                schema: "media",
                table: "TemporaryUploads",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TemporaryUploads_UploaderId_ExpiresAt",
                schema: "media",
                table: "TemporaryUploads",
                columns: new[] { "UploaderId", "ExpiresAt" });
        }
    }
}
