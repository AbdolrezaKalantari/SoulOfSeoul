using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoulOfSeoul.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Remove_TitleTrack : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tracks_Albums_AlbumId",
                table: "Tracks");

            migrationBuilder.DropIndex(
                name: "IX_Tracks_AlbumId_TrackNumber",
                table: "Tracks");

            migrationBuilder.DropColumn(
                name: "IsTitleTrack",
                table: "Tracks");

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_AlbumId_TrackNumber",
                table: "Tracks",
                columns: new[] { "AlbumId", "TrackNumber" },
                unique: true)
                .Annotation("SqlServer:Include", new[] { "Title", "TitleFa", "Slug", "AudioDuration", "IsPublished", "PlayCount" });

            migrationBuilder.AddForeignKey(
                name: "FK_Tracks_Albums_AlbumId",
                table: "Tracks",
                column: "AlbumId",
                principalTable: "Albums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tracks_Albums_AlbumId",
                table: "Tracks");

            migrationBuilder.DropIndex(
                name: "IX_Tracks_AlbumId_TrackNumber",
                table: "Tracks");

            migrationBuilder.AddColumn<bool>(
                name: "IsTitleTrack",
                table: "Tracks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_AlbumId_TrackNumber",
                table: "Tracks",
                columns: new[] { "AlbumId", "TrackNumber" },
                unique: true)
                .Annotation("SqlServer:Include", new[] { "Title", "TitleFa", "Slug", "AudioDuration", "IsTitleTrack", "IsPublished", "PlayCount" });

            migrationBuilder.AddForeignKey(
                name: "FK_Tracks_Albums_AlbumId",
                table: "Tracks",
                column: "AlbumId",
                principalTable: "Albums",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
