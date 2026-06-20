using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LME.Data.Migrations
{
    public partial class SMSProfile : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SMSProfile",
                columns: table => new
                {
                    Id = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    AppName = table.Column<string>(maxLength: 50, nullable: false),
                    SMSMinQty = table.Column<double>(nullable: true),
                    ConfirmEmail = table.Column<bool>(nullable: true),
                    SmtpAddress = table.Column<string>(maxLength: 36, nullable: true),
                    Port = table.Column<string>(maxLength: 36, nullable: true),
                    Username = table.Column<string>(maxLength: 36, nullable: true),
                    Password = table.Column<string>(maxLength: 36, nullable: true),
                    Profile = table.Column<string>(maxLength: 36, nullable: true),
                    SMSUserName = table.Column<string>(maxLength: 36, nullable: true),
                    SMSPassword = table.Column<string>(maxLength: 36, nullable: true),
                    SMSsubUserName = table.Column<string>(maxLength: 36, nullable: true),
                    IsActive = table.Column<bool>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SMSProfile", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SMSProfile");
        }
    }
}
