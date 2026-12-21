using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServerOver.Migrations
{
    /// <inheritdoc />
    public partial class AddComandMessageData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AutoCommandMessage",
                table: "exvs2ob_message_setting",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "djyx_ib_command_message_data",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MessageSettingId = table.Column<int>(type: "INTEGER", nullable: false),
                    Type = table.Column<uint>(type: "INTEGER", nullable: false),
                    StartMessageId = table.Column<uint>(type: "INTEGER", nullable: false),
                    StartMessageText = table.Column<string>(type: "TEXT", nullable: false),
                    UpMessageId = table.Column<uint>(type: "INTEGER", nullable: false),
                    UpMessageText = table.Column<string>(type: "TEXT", nullable: false),
                    DownMessageId = table.Column<uint>(type: "INTEGER", nullable: false),
                    DownMessageText = table.Column<string>(type: "TEXT", nullable: false),
                    LeftMessageId = table.Column<uint>(type: "INTEGER", nullable: false),
                    LeftMessageText = table.Column<string>(type: "TEXT", nullable: false),
                    RightMessageId = table.Column<uint>(type: "INTEGER", nullable: false),
                    RightMessageText = table.Column<string>(type: "TEXT", nullable: false),
                    EndMessageId = table.Column<uint>(type: "INTEGER", nullable: false),
                    EndMessageText = table.Column<string>(type: "TEXT", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdateTime = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_djyx_ib_command_message_data", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_djyx_ib_command_message_data_Id",
                table: "djyx_ib_command_message_data",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_djyx_ib_command_message_data_MessageSettingId",
                table: "djyx_ib_command_message_data",
                column: "MessageSettingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "djyx_ib_command_message_data");

            migrationBuilder.DropColumn(
                name: "AutoCommandMessage",
                table: "exvs2ob_message_setting");
        }
    }
}
