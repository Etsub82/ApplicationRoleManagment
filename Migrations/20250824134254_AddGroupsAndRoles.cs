using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ApplicationRoleManagment.Migrations
{
    /// <inheritdoc />
    public partial class AddGroupsAndRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GroupRoles");

            migrationBuilder.AddColumn<int>(
                name: "ApplicationGroupId",
                table: "Roles",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "ApplicationGroupId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                column: "ApplicationGroupId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                column: "ApplicationGroupId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                column: "ApplicationGroupId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ApplicationGroupId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Roles_ApplicationGroupId",
                table: "Roles",
                column: "ApplicationGroupId");

            migrationBuilder.AddForeignKey(
                name: "FK_Roles_ApplicationGroups_ApplicationGroupId",
                table: "Roles",
                column: "ApplicationGroupId",
                principalTable: "ApplicationGroups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Roles_ApplicationGroups_ApplicationGroupId",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Roles_ApplicationGroupId",
                table: "Roles");

            migrationBuilder.DropColumn(
                name: "ApplicationGroupId",
                table: "Roles");

            migrationBuilder.CreateTable(
                name: "GroupRoles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ApplicationGroupId = table.Column<int>(type: "int", nullable: false),
                    RoleModelId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GroupRoles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GroupRoles_ApplicationGroups_ApplicationGroupId",
                        column: x => x.ApplicationGroupId,
                        principalTable: "ApplicationGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GroupRoles_Roles_RoleModelId",
                        column: x => x.RoleModelId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GroupRoles_ApplicationGroupId",
                table: "GroupRoles",
                column: "ApplicationGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_GroupRoles_RoleModelId",
                table: "GroupRoles",
                column: "RoleModelId");
        }
    }
}
