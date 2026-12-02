using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace MoodleRedesigned.Infrastructure.Migrations;

[DbContext(typeof(MoodleRedesignedContext))]
[Migration("20261202130000_IdentitySessions")]
public partial class IdentitySessions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(name: "Language", table: "AspNetUsers", type: "text", nullable: false, defaultValue: "ru");
        migrationBuilder.AddColumn<string>(name: "TimeZone", table: "AspNetUsers", type: "text", nullable: false, defaultValue: "UTC");
        migrationBuilder.AddColumn<DateTime>(name: "FirstLoginAtUtc", table: "AspNetUsers", type: "timestamp with time zone", nullable: true);
        migrationBuilder.AddColumn<DateTime>(name: "LastLoginAtUtc", table: "AspNetUsers", type: "timestamp with time zone", nullable: true);
        migrationBuilder.CreateTable(name: "UserSessions", columns: table => new
        {
            Id = table.Column<Guid>(type: "uuid", nullable: false), UserId = table.Column<Guid>(type: "uuid", nullable: false),
            RefreshTokenHash = table.Column<string>(type: "text", nullable: false), CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            LastSeenAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false), ExpiresAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            RevokedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true), IpAddress = table.Column<string>(type: "text", nullable: true), UserAgent = table.Column<string>(type: "text", nullable: true)
        }, constraints: table => { table.PrimaryKey("PK_UserSessions", x => x.Id); table.ForeignKey("FK_UserSessions_AspNetUsers_UserId", x => x.UserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade); });
        migrationBuilder.CreateIndex("IX_UserSessions_RefreshTokenHash", "UserSessions", "RefreshTokenHash", unique: true);
        migrationBuilder.CreateIndex("IX_UserSessions_UserId", "UserSessions", "UserId");
        migrationBuilder.CreateTable(name: "QrLoginTokens", columns: table => new
        {
            Id = table.Column<Guid>(type: "uuid", nullable: false), UserId = table.Column<Guid>(type: "uuid", nullable: false), TokenHash = table.Column<string>(type: "text", nullable: false),
            CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false), ExpiresAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false), ConsumedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
        }, constraints: table => { table.PrimaryKey("PK_QrLoginTokens", x => x.Id); table.ForeignKey("FK_QrLoginTokens_AspNetUsers_UserId", x => x.UserId, "AspNetUsers", "Id", onDelete: ReferentialAction.Cascade); });
        migrationBuilder.CreateIndex("IX_QrLoginTokens_TokenHash", "QrLoginTokens", "TokenHash", unique: true);
        migrationBuilder.CreateIndex("IX_QrLoginTokens_UserId", "QrLoginTokens", "UserId");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable("UserSessions"); migrationBuilder.DropTable("QrLoginTokens");
        migrationBuilder.DropColumn("Language", "AspNetUsers"); migrationBuilder.DropColumn("TimeZone", "AspNetUsers");
        migrationBuilder.DropColumn("FirstLoginAtUtc", "AspNetUsers"); migrationBuilder.DropColumn("LastLoginAtUtc", "AspNetUsers");
    }
}
