using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace comentapp.persistence.Migrations
{
    /// <inheritdoc />
    public partial class AccountAndPageConfig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ProfilePhotoUrl",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "AllowLinks",
                table: "Creators",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "CoverPhotoUrl",
                table: "Creators",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "MinimumAmount",
                table: "Creators",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PresetAmounts",
                table: "Creators",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfilePhotoUrl",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "AllowLinks",
                table: "Creators");

            migrationBuilder.DropColumn(
                name: "CoverPhotoUrl",
                table: "Creators");

            migrationBuilder.DropColumn(
                name: "MinimumAmount",
                table: "Creators");

            migrationBuilder.DropColumn(
                name: "PresetAmounts",
                table: "Creators");
        }
    }
}
