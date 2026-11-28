using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoulOfSeoul.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update_ArtistModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "Debut",
                table: "Artists",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FollowersCount",
                table: "Artists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Users_CreatedAt",
                table: "Users",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Stories_IsActive_ExpiresAt",
                table: "Stories",
                columns: new[] { "IsActive", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_CreateAt",
                table: "Contacts",
                column: "CreateAt");

            migrationBuilder.CreateIndex(
                name: "IX_Contacts_Status",
                table: "Contacts",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Artists_FollowersCount",
                table: "Artists",
                column: "FollowersCount",
                filter: "[IsActive] = 1");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Artists_Follower_NonNegative",
                table: "Artists",
                sql: "[FollowersCount] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_CreatedAt",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Stories_IsActive_ExpiresAt",
                table: "Stories");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_CreateAt",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Contacts_Status",
                table: "Contacts");

            migrationBuilder.DropIndex(
                name: "IX_Artists_FollowersCount",
                table: "Artists");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Artists_Follower_NonNegative",
                table: "Artists");

            migrationBuilder.DropColumn(
                name: "Debut",
                table: "Artists");

            migrationBuilder.DropColumn(
                name: "FollowersCount",
                table: "Artists");
        }
    }
}
