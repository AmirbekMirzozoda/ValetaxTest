using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCascadeBehaviorToNodeParentId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_nodes_nodes_parent_id",
                schema: "public",
                table: "nodes");

            migrationBuilder.AddForeignKey(
                name: "FK_nodes_nodes_parent_id",
                schema: "public",
                table: "nodes",
                column: "parent_id",
                principalSchema: "public",
                principalTable: "nodes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_nodes_nodes_parent_id",
                schema: "public",
                table: "nodes");

            migrationBuilder.AddForeignKey(
                name: "FK_nodes_nodes_parent_id",
                schema: "public",
                table: "nodes",
                column: "parent_id",
                principalSchema: "public",
                principalTable: "nodes",
                principalColumn: "id");
        }
    }
}
