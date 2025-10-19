using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Demo1.Migrations
{
    /// <inheritdoc />
    public partial class dd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArtPieces_Customers_customerid",
                table: "ArtPieces");

            migrationBuilder.DropForeignKey(
                name: "FK_CategorysArtPieces_ArtPieces_ArtPiecesId",
                table: "CategorysArtPieces");

            migrationBuilder.DropForeignKey(
                name: "FK_CategorysArtPieces_Categorys_categoriesId",
                table: "CategorysArtPieces");

            migrationBuilder.DropForeignKey(
                name: "FK_LoyaltyCards_Customers_customerId",
                table: "LoyaltyCards");

            migrationBuilder.DropIndex(
                name: "IX_LoyaltyCards_customerId",
                table: "LoyaltyCards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_CategorysArtPieces",
                table: "CategorysArtPieces");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categorys",
                table: "Categorys");

            migrationBuilder.RenameTable(
                name: "CategorysArtPieces",
                newName: "ArtPieceCategory");

            migrationBuilder.RenameTable(
                name: "Categorys",
                newName: "Categories");

            migrationBuilder.RenameColumn(
                name: "customerId",
                table: "LoyaltyCards",
                newName: "CustomerId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "LoyaltyCards",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "Customers",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Customers",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "customerid",
                table: "ArtPieces",
                newName: "CustomerId");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "ArtPieces",
                newName: "Title");

            migrationBuilder.RenameIndex(
                name: "IX_ArtPieces_customerid",
                table: "ArtPieces",
                newName: "IX_ArtPieces_CustomerId");

            migrationBuilder.RenameColumn(
                name: "categoriesId",
                table: "ArtPieceCategory",
                newName: "CategoriesId");

            migrationBuilder.RenameIndex(
                name: "IX_CategorysArtPieces_categoriesId",
                table: "ArtPieceCategory",
                newName: "IX_ArtPieceCategory_CategoriesId");

            migrationBuilder.RenameIndex(
                name: "IX_Categorys_Name",
                table: "Categories",
                newName: "IX_Categories_Name");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ArtPieceCategory",
                table: "ArtPieceCategory",
                columns: new[] { "ArtPiecesId", "CategoriesId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyCards_CustomerId",
                table: "LoyaltyCards",
                column: "CustomerId",
                unique: true,
                filter: "[CustomerId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ArtPieceCategory_ArtPieces_ArtPiecesId",
                table: "ArtPieceCategory",
                column: "ArtPiecesId",
                principalTable: "ArtPieces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArtPieceCategory_Categories_CategoriesId",
                table: "ArtPieceCategory",
                column: "CategoriesId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ArtPieces_Customers_CustomerId",
                table: "ArtPieces",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LoyaltyCards_Customers_CustomerId",
                table: "LoyaltyCards",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ArtPieceCategory_ArtPieces_ArtPiecesId",
                table: "ArtPieceCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_ArtPieceCategory_Categories_CategoriesId",
                table: "ArtPieceCategory");

            migrationBuilder.DropForeignKey(
                name: "FK_ArtPieces_Customers_CustomerId",
                table: "ArtPieces");

            migrationBuilder.DropForeignKey(
                name: "FK_LoyaltyCards_Customers_CustomerId",
                table: "LoyaltyCards");

            migrationBuilder.DropIndex(
                name: "IX_LoyaltyCards_CustomerId",
                table: "LoyaltyCards");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ArtPieceCategory",
                table: "ArtPieceCategory");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "Categorys");

            migrationBuilder.RenameTable(
                name: "ArtPieceCategory",
                newName: "CategorysArtPieces");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "LoyaltyCards",
                newName: "customerId");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "LoyaltyCards",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "Customers",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Customers",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "ArtPieces",
                newName: "customerid");

            migrationBuilder.RenameColumn(
                name: "Title",
                table: "ArtPieces",
                newName: "Name");

            migrationBuilder.RenameIndex(
                name: "IX_ArtPieces_CustomerId",
                table: "ArtPieces",
                newName: "IX_ArtPieces_customerid");

            migrationBuilder.RenameIndex(
                name: "IX_Categories_Name",
                table: "Categorys",
                newName: "IX_Categorys_Name");

            migrationBuilder.RenameColumn(
                name: "CategoriesId",
                table: "CategorysArtPieces",
                newName: "categoriesId");

            migrationBuilder.RenameIndex(
                name: "IX_ArtPieceCategory_CategoriesId",
                table: "CategorysArtPieces",
                newName: "IX_CategorysArtPieces_categoriesId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categorys",
                table: "Categorys",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_CategorysArtPieces",
                table: "CategorysArtPieces",
                columns: new[] { "ArtPiecesId", "categoriesId" });

            migrationBuilder.CreateIndex(
                name: "IX_LoyaltyCards_customerId",
                table: "LoyaltyCards",
                column: "customerId",
                unique: true,
                filter: "[customerId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_ArtPieces_Customers_customerid",
                table: "ArtPieces",
                column: "customerid",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CategorysArtPieces_ArtPieces_ArtPiecesId",
                table: "CategorysArtPieces",
                column: "ArtPiecesId",
                principalTable: "ArtPieces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CategorysArtPieces_Categorys_categoriesId",
                table: "CategorysArtPieces",
                column: "categoriesId",
                principalTable: "Categorys",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LoyaltyCards_Customers_customerId",
                table: "LoyaltyCards",
                column: "customerId",
                principalTable: "Customers",
                principalColumn: "Id");
        }
    }
}
