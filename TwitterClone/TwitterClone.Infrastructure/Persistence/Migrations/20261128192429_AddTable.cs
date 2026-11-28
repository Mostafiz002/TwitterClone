using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TwitterClone.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Retweets",
                table: "Retweets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Messages",
                table: "Messages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Likes",
                table: "Likes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Follows",
                table: "Follows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Bookmarks",
                table: "Bookmarks");

            migrationBuilder.RenameTable(
                name: "Retweets",
                newName: "retweets");

            migrationBuilder.RenameTable(
                name: "Messages",
                newName: "messages");

            migrationBuilder.RenameTable(
                name: "Likes",
                newName: "likes");

            migrationBuilder.RenameTable(
                name: "Follows",
                newName: "follows");

            migrationBuilder.RenameTable(
                name: "Bookmarks",
                newName: "bookmarks");

            migrationBuilder.AlterColumn<string>(
                name: "Comment",
                table: "retweets",
                type: "character varying(280)",
                maxLength: 280,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<bool>(
                name: "IsRead",
                table: "messages",
                type: "boolean",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "messages",
                type: "character varying(5000)",
                maxLength: 5000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "PK_retweets",
                table: "retweets",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_messages",
                table: "messages",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_likes",
                table: "likes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_follows",
                table: "follows",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_bookmarks",
                table: "bookmarks",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_retweets_TweetId",
                table: "retweets",
                column: "TweetId");

            migrationBuilder.CreateIndex(
                name: "IX_retweets_UserId",
                table: "retweets",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_messages_ReceiverId",
                table: "messages",
                column: "ReceiverId");

            migrationBuilder.CreateIndex(
                name: "IX_messages_SenderId",
                table: "messages",
                column: "SenderId");

            migrationBuilder.CreateIndex(
                name: "IX_messages_SentAt",
                table: "messages",
                column: "SentAt");

            migrationBuilder.CreateIndex(
                name: "IX_likes_TweetId",
                table: "likes",
                column: "TweetId");

            migrationBuilder.CreateIndex(
                name: "IX_likes_UserId_TweetId",
                table: "likes",
                columns: new[] { "UserId", "TweetId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_follows_FollowerId_FollowingId",
                table: "follows",
                columns: new[] { "FollowerId", "FollowingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_follows_FollowingId",
                table: "follows",
                column: "FollowingId");

            migrationBuilder.CreateIndex(
                name: "IX_bookmarks_TweetId",
                table: "bookmarks",
                column: "TweetId");

            migrationBuilder.CreateIndex(
                name: "IX_bookmarks_UserId_TweetId",
                table: "bookmarks",
                columns: new[] { "UserId", "TweetId" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_bookmarks_Users_UserId",
                table: "bookmarks",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_bookmarks_tweets_TweetId",
                table: "bookmarks",
                column: "TweetId",
                principalTable: "tweets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_follows_Users_FollowerId",
                table: "follows",
                column: "FollowerId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_follows_Users_FollowingId",
                table: "follows",
                column: "FollowingId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_likes_Users_UserId",
                table: "likes",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_likes_tweets_TweetId",
                table: "likes",
                column: "TweetId",
                principalTable: "tweets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_messages_Users_ReceiverId",
                table: "messages",
                column: "ReceiverId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_messages_Users_SenderId",
                table: "messages",
                column: "SenderId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_retweets_Users_UserId",
                table: "retweets",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_retweets_tweets_TweetId",
                table: "retweets",
                column: "TweetId",
                principalTable: "tweets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bookmarks_Users_UserId",
                table: "bookmarks");

            migrationBuilder.DropForeignKey(
                name: "FK_bookmarks_tweets_TweetId",
                table: "bookmarks");

            migrationBuilder.DropForeignKey(
                name: "FK_follows_Users_FollowerId",
                table: "follows");

            migrationBuilder.DropForeignKey(
                name: "FK_follows_Users_FollowingId",
                table: "follows");

            migrationBuilder.DropForeignKey(
                name: "FK_likes_Users_UserId",
                table: "likes");

            migrationBuilder.DropForeignKey(
                name: "FK_likes_tweets_TweetId",
                table: "likes");

            migrationBuilder.DropForeignKey(
                name: "FK_messages_Users_ReceiverId",
                table: "messages");

            migrationBuilder.DropForeignKey(
                name: "FK_messages_Users_SenderId",
                table: "messages");

            migrationBuilder.DropForeignKey(
                name: "FK_retweets_Users_UserId",
                table: "retweets");

            migrationBuilder.DropForeignKey(
                name: "FK_retweets_tweets_TweetId",
                table: "retweets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_retweets",
                table: "retweets");

            migrationBuilder.DropIndex(
                name: "IX_retweets_TweetId",
                table: "retweets");

            migrationBuilder.DropIndex(
                name: "IX_retweets_UserId",
                table: "retweets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_messages",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "IX_messages_ReceiverId",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "IX_messages_SenderId",
                table: "messages");

            migrationBuilder.DropIndex(
                name: "IX_messages_SentAt",
                table: "messages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_likes",
                table: "likes");

            migrationBuilder.DropIndex(
                name: "IX_likes_TweetId",
                table: "likes");

            migrationBuilder.DropIndex(
                name: "IX_likes_UserId_TweetId",
                table: "likes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_follows",
                table: "follows");

            migrationBuilder.DropIndex(
                name: "IX_follows_FollowerId_FollowingId",
                table: "follows");

            migrationBuilder.DropIndex(
                name: "IX_follows_FollowingId",
                table: "follows");

            migrationBuilder.DropPrimaryKey(
                name: "PK_bookmarks",
                table: "bookmarks");

            migrationBuilder.DropIndex(
                name: "IX_bookmarks_TweetId",
                table: "bookmarks");

            migrationBuilder.DropIndex(
                name: "IX_bookmarks_UserId_TweetId",
                table: "bookmarks");

            migrationBuilder.RenameTable(
                name: "retweets",
                newName: "Retweets");

            migrationBuilder.RenameTable(
                name: "messages",
                newName: "Messages");

            migrationBuilder.RenameTable(
                name: "likes",
                newName: "Likes");

            migrationBuilder.RenameTable(
                name: "follows",
                newName: "Follows");

            migrationBuilder.RenameTable(
                name: "bookmarks",
                newName: "Bookmarks");

            migrationBuilder.AlterColumn<string>(
                name: "Comment",
                table: "Retweets",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(280)",
                oldMaxLength: 280,
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "IsRead",
                table: "Messages",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "Content",
                table: "Messages",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(5000)",
                oldMaxLength: 5000);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Retweets",
                table: "Retweets",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Messages",
                table: "Messages",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Likes",
                table: "Likes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Follows",
                table: "Follows",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Bookmarks",
                table: "Bookmarks",
                column: "Id");
        }
    }
}
