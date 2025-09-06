using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SLMS.Data.Migrations
{
    public partial class MigrateDate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Objects_Users_UsersId",
                table: "Objects");

            migrationBuilder.DropIndex(
                name: "IX_Objects_UsersId",
                table: "Objects");


            migrationBuilder.AddColumn<bool>(
                name: "IsAutoCrawler",
                table: "Topics",
                type: "bit",
                nullable: true);



            migrationBuilder.AlterColumn<int>(
                name: "SentimentType",
                table: "Posts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ReactionCount",
                table: "Posts",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "AuthorImageUrl",
                table: "Posts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsLacking",
                table: "Posts",
                type: "bit",
                nullable: true);



            migrationBuilder.AddColumn<string>(
                name: "SecObjectId",
                table: "Objects",
                type: "nvarchar(max)",
                nullable: true);



            migrationBuilder.AddColumn<string>(
                name: "AuthorImageUrl",
                table: "Comments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OriginParentCommentId",
                table: "Comments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentCommentId",
                table: "Comments",
                type: "uniqueidentifier",
                nullable: true);


            migrationBuilder.CreateTable(
                name: "SystemBalanceHistories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SnapshotDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalBalance = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemBalanceHistories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SystemCosts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SystemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    systemPlatform = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SystemProducer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CurrentPackage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostByMonth = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SubcribedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SystemCosts", x => x.Id);
                });

 

            migrationBuilder.CreateIndex(
                name: "IX_Objects_UserId",
                table: "Objects",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ParentCommentId",
                table: "Comments",
                column: "ParentCommentId");


            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Comments_ParentCommentId",
                table: "Comments",
                column: "ParentCommentId",
                principalTable: "Comments",
                principalColumn: "Id");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Comments_ParentCommentId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Objects_Users_UserId",
                table: "Objects");

            migrationBuilder.DropTable(
                name: "FacebookAccessTokens");

            migrationBuilder.DropTable(
                name: "Settings");

            migrationBuilder.DropTable(
                name: "SystemBalanceHistories");

            migrationBuilder.DropTable(
                name: "SystemCosts");

            migrationBuilder.DropTable(
                name: "UserOtpTemps");

            migrationBuilder.DropTable(
                name: "WalletTransactions");

            migrationBuilder.DropTable(
                name: "WithdrawalRequests");

            migrationBuilder.DropTable(
                name: "Wallets");

            migrationBuilder.DropIndex(
                name: "IX_Objects_UserId",
                table: "Objects");

            migrationBuilder.DropIndex(
                name: "IX_Comments_ParentCommentId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsAdmin",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsAutoCrawler",
                table: "Topics");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "Topics");

            migrationBuilder.DropColumn(
                name: "AuthorImageUrl",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "IsLacking",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "MediaCrisisType",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "OriginId",
                table: "Objects");

            migrationBuilder.DropColumn(
                name: "SecObjectId",
                table: "Objects");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Objects");

            migrationBuilder.DropColumn(
                name: "AuthorImageUrl",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "OriginParentCommentId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "ParentCommentId",
                table: "Comments");

            migrationBuilder.AlterColumn<int>(
                name: "SentimentType",
                table: "Posts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ReactionCount",
                table: "Posts",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UsersId",
                table: "Objects",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Objects_UsersId",
                table: "Objects",
                column: "UsersId");

            migrationBuilder.AddForeignKey(
                name: "FK_Objects_Users_UsersId",
                table: "Objects",
                column: "UsersId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
