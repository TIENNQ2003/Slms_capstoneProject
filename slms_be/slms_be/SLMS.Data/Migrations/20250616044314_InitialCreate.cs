using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SLMS.Data.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "Notifications",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
            //        Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        SentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        NotificationType = table.Column<int>(type: "int", nullable: false),
            //        Link = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Notifications", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Users",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Password = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Address = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Users", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "NotificationStatus",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        NotificationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        IsRead = table.Column<bool>(type: "bit", nullable: false),
            //        ReadAt = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_NotificationStatus", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_NotificationStatus_Notifications_NotificationId",
            //            column: x => x.NotificationId,
            //            principalTable: "Notifications",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //        table.ForeignKey(
            //            name: "FK_NotificationStatus_Users_UserId",
            //            column: x => x.UserId,
            //            principalTable: "Users",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Objects",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        ObjectPlatform = table.Column<int>(type: "int", nullable: false),
            //        Type = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        UsersId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Objects", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_Objects_Users_UsersId",
            //            column: x => x.UsersId,
            //            principalTable: "Users",
            //            principalColumn: "Id");
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Topics",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        LastCrawlDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        SearchType = table.Column<int>(type: "int", nullable: false),
            //        CrawlDateFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Topics", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_Topics_Users_UserId",
            //            column: x => x.UserId,
            //            principalTable: "Users",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Posts",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        ObjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        TopicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        SummaryContent = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        ReactionCount = table.Column<int>(type: "int", nullable: false),
            //        ReactionDetail = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        OriginUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        OriginPostId = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        SentimentType = table.Column<int>(type: "int", nullable: false),
            //        PostPlatform = table.Column<int>(type: "int", nullable: false),
            //        MediaEffectType = table.Column<int>(type: "int", nullable: true),
            //        ReshareCount = table.Column<int>(type: "int", nullable: true),
            //        CommentCount = table.Column<int>(type: "int", nullable: true),
            //        ViewCount = table.Column<int>(type: "int", nullable: true),
            //        MediaEffectSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
            //        PublishDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Posts", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_Posts_Objects_ObjectId",
            //            column: x => x.ObjectId,
            //            principalTable: "Objects",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Restrict);
            //        table.ForeignKey(
            //            name: "FK_Posts_Topics_TopicId",
            //            column: x => x.TopicId,
            //            principalTable: "Topics",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Restrict);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "TopicKeyWords",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        TopicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        Keywords = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_TopicKeyWords", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_TopicKeyWords_Topics_TopicId",
            //            column: x => x.TopicId,
            //            principalTable: "Topics",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "TopicObjects",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        ObjectId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        TopicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_TopicObjects", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_TopicObjects_Objects_ObjectId",
            //            column: x => x.ObjectId,
            //            principalTable: "Objects",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Restrict);
            //        table.ForeignKey(
            //            name: "FK_TopicObjects_Topics_TopicId",
            //            column: x => x.TopicId,
            //            principalTable: "Topics",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Restrict);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "TopicSettings",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        TopicId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        CrawlTime = table.Column<TimeSpan>(type: "time", nullable: false),
            //        LastCrawlTime = table.Column<TimeSpan>(type: "time", nullable: false),
            //        LastCrawlDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_TopicSettings", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_TopicSettings_Topics_TopicId",
            //            column: x => x.TopicId,
            //            principalTable: "Topics",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Comments",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        PostId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        OriginCommentId = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        CommentUserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
            //        CommentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        ReactionCount = table.Column<int>(type: "int", nullable: false),
            //        ReplyCount = table.Column<int>(type: "int", nullable: false),
            //        CommentSentimentType = table.Column<int>(type: "int", nullable: false),
            //        IsActive = table.Column<bool>(type: "bit", nullable: false),
            //        CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
            //        UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        DeletedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
            //        CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
            //        UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
            //        DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Comments", x => x.Id);
            //        table.ForeignKey(
            //            name: "FK_Comments_Posts_PostId",
            //            column: x => x.PostId,
            //            principalTable: "Posts",
            //            principalColumn: "Id",
            //            onDelete: ReferentialAction.Cascade);
            //    });

            //migrationBuilder.CreateIndex(
            //    name: "IX_Comments_PostId",
            //    table: "Comments",
            //    column: "PostId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_NotificationStatus_NotificationId",
            //    table: "NotificationStatus",
            //    column: "NotificationId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_NotificationStatus_UserId",
            //    table: "NotificationStatus",
            //    column: "UserId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Objects_UsersId",
            //    table: "Objects",
            //    column: "UsersId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Posts_ObjectId",
            //    table: "Posts",
            //    column: "ObjectId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Posts_TopicId",
            //    table: "Posts",
            //    column: "TopicId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_TopicKeyWords_TopicId",
            //    table: "TopicKeyWords",
            //    column: "TopicId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_TopicObjects_ObjectId",
            //    table: "TopicObjects",
            //    column: "ObjectId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_TopicObjects_TopicId",
            //    table: "TopicObjects",
            //    column: "TopicId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_Topics_UserId",
            //    table: "Topics",
            //    column: "UserId");

            //migrationBuilder.CreateIndex(
            //    name: "IX_TopicSettings_TopicId",
            //    table: "TopicSettings",
            //    column: "TopicId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "Comments");

            //migrationBuilder.DropTable(
            //    name: "NotificationStatus");

            //migrationBuilder.DropTable(
            //    name: "TopicKeyWords");

            //migrationBuilder.DropTable(
            //    name: "TopicObjects");

            //migrationBuilder.DropTable(
            //    name: "TopicSettings");

            //migrationBuilder.DropTable(
            //    name: "Posts");

            //migrationBuilder.DropTable(
            //    name: "Notifications");

            //migrationBuilder.DropTable(
            //    name: "Objects");

            //migrationBuilder.DropTable(
            //    name: "Topics");

            //migrationBuilder.DropTable(
            //    name: "Users");
        }
    }
}
