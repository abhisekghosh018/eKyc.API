using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialBaseline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.CreateTable(
            //    name: "DlqMessages",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        MessageId = table.Column<Guid>(type: "uuid", nullable: false),
            //        CorrelationId = table.Column<string>(type: "text", nullable: false),
            //        UserId = table.Column<Guid>(type: "uuid", nullable: false),
            //        UserName = table.Column<string>(type: "text", nullable: false),
            //        Email = table.Column<string>(type: "text", nullable: false),
            //        QueueName = table.Column<string>(type: "text", nullable: false),
            //        FailureReason = table.Column<string>(type: "text", nullable: false),
            //        Payload = table.Column<string>(type: "text", nullable: false),
            //        RetryCount = table.Column<int>(type: "integer", nullable: false),
            //        ReplayCount = table.Column<int>(type: "integer", nullable: false),
            //        IsResolved = table.Column<bool>(type: "boolean", nullable: false),
            //        FailedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
            //        ReplayedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
            //        ResolvedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_DlqMessages", x => x.Id);
            //    });

            //migrationBuilder.CreateTable(
            //    name: "Users",
            //    columns: table => new
            //    {
            //        Id = table.Column<Guid>(type: "uuid", nullable: false),
            //        FullName = table.Column<string>(type: "text", nullable: false),
            //        Email = table.Column<string>(type: "text", nullable: false)
            //    },
            //    constraints: table =>
            //    {
            //        table.PrimaryKey("PK_Users", x => x.Id);
            //    });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            //migrationBuilder.DropTable(
            //    name: "DlqMessages");

            //migrationBuilder.DropTable(
            //    name: "Users");
        }
    }
}
