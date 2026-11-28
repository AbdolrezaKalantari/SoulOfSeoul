using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoulOfSeoul.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_propTo_ArtistModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Artists_Follower_NonNegative",
                table: "Artists");

            migrationBuilder.AddColumn<string>(
                name: "CompanyName",
                table: "Artists",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Artists_Follower_NonNegative",
                table: "Artists",
                sql: "[FollowersCount] >= 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Artists_Follower_NonNegative",
                table: "Artists");

            migrationBuilder.DropColumn(
                name: "CompanyName",
                table: "Artists");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Artists_Follower_NonNegative",
                table: "Artists",
                sql: "[Follower] >= 0");
        }
    }
}
