using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplicationRoleManagment.Migrations
{
    /// <inheritdoc />
    public partial class AddAppIdAppKeyCreatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_ApplicationGroups_ApplicationGroupId",
                table: "Applications");

            migrationBuilder.RenameColumn(
                name: "ApplicationGroupId",
                table: "Applications",
                newName: "GroupId");

            migrationBuilder.RenameIndex(
                name: "IX_Applications_ApplicationGroupId",
                table: "Applications",
                newName: "IX_Applications_GroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_ApplicationGroups_GroupId",
                table: "Applications",
                column: "GroupId",
                principalTable: "ApplicationGroups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Applications_ApplicationGroups_GroupId",
                table: "Applications");

            migrationBuilder.RenameColumn(
                name: "GroupId",
                table: "Applications",
                newName: "ApplicationGroupId");

            migrationBuilder.RenameIndex(
                name: "IX_Applications_GroupId",
                table: "Applications",
                newName: "IX_Applications_ApplicationGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Applications_ApplicationGroups_ApplicationGroupId",
                table: "Applications",
                column: "ApplicationGroupId",
                principalTable: "ApplicationGroups",
                principalColumn: "Id");
        }
    }
}
