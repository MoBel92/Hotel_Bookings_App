using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DATA.Migrations
{
    /// <inheritdoc />
    public partial class FixRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Amenities_HotelArticles_HotelId",
                table: "Amenities");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_HotelArticles_HotelID",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Rooms_RoomId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_HotelArticles_Users_OwnerId",
                table: "HotelArticles");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Users_UserId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Wishlists_HotelArticles_HotelId",
                table: "Wishlists");

            migrationBuilder.DropIndex(
                name: "IX_Wishlists_HotelId",
                table: "Wishlists");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_HotelID",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Amenities_HotelId",
                table: "Amenities");

            migrationBuilder.AddColumn<int>(
                name: "HotelArticleHotelID",
                table: "Wishlists",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "HotelArticleHotelID",
                table: "Bookings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "HotelArticleHotelID",
                table: "Amenities",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_HotelArticleHotelID",
                table: "Wishlists",
                column: "HotelArticleHotelID");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_HotelArticleHotelID",
                table: "Bookings",
                column: "HotelArticleHotelID");

            migrationBuilder.CreateIndex(
                name: "IX_Amenities_HotelArticleHotelID",
                table: "Amenities",
                column: "HotelArticleHotelID");

            migrationBuilder.AddForeignKey(
                name: "FK_Amenities_HotelArticles_HotelArticleHotelID",
                table: "Amenities",
                column: "HotelArticleHotelID",
                principalTable: "HotelArticles",
                principalColumn: "HotelID");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_HotelArticles_HotelArticleHotelID",
                table: "Bookings",
                column: "HotelArticleHotelID",
                principalTable: "HotelArticles",
                principalColumn: "HotelID");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Rooms_RoomId",
                table: "Bookings",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "RoomId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_HotelArticles_Users_OwnerId",
                table: "HotelArticles",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "IdUser");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Users_UserId",
                table: "Payments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Wishlists_HotelArticles_HotelArticleHotelID",
                table: "Wishlists",
                column: "HotelArticleHotelID",
                principalTable: "HotelArticles",
                principalColumn: "HotelID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Amenities_HotelArticles_HotelArticleHotelID",
                table: "Amenities");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_HotelArticles_HotelArticleHotelID",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Rooms_RoomId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_HotelArticles_Users_OwnerId",
                table: "HotelArticles");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Users_UserId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Wishlists_HotelArticles_HotelArticleHotelID",
                table: "Wishlists");

            migrationBuilder.DropIndex(
                name: "IX_Wishlists_HotelArticleHotelID",
                table: "Wishlists");

            migrationBuilder.DropIndex(
                name: "IX_Bookings_HotelArticleHotelID",
                table: "Bookings");

            migrationBuilder.DropIndex(
                name: "IX_Amenities_HotelArticleHotelID",
                table: "Amenities");

            migrationBuilder.DropColumn(
                name: "HotelArticleHotelID",
                table: "Wishlists");

            migrationBuilder.DropColumn(
                name: "HotelArticleHotelID",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "HotelArticleHotelID",
                table: "Amenities");

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_HotelId",
                table: "Wishlists",
                column: "HotelId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_HotelID",
                table: "Bookings",
                column: "HotelID");

            migrationBuilder.CreateIndex(
                name: "IX_Amenities_HotelId",
                table: "Amenities",
                column: "HotelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Amenities_HotelArticles_HotelId",
                table: "Amenities",
                column: "HotelId",
                principalTable: "HotelArticles",
                principalColumn: "HotelID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_HotelArticles_HotelID",
                table: "Bookings",
                column: "HotelID",
                principalTable: "HotelArticles",
                principalColumn: "HotelID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Rooms_RoomId",
                table: "Bookings",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "RoomId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_HotelArticles_Users_OwnerId",
                table: "HotelArticles",
                column: "OwnerId",
                principalTable: "Users",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Users_UserId",
                table: "Payments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "IdUser",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Wishlists_HotelArticles_HotelId",
                table: "Wishlists",
                column: "HotelId",
                principalTable: "HotelArticles",
                principalColumn: "HotelID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
