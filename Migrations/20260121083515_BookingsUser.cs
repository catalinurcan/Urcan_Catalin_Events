using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Urcan_Catalin_Events.Migrations
{
    /// <inheritdoc />
    public partial class BookingsUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Event_EventId",
                table: "Booking");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Booking",
                newName: "UserID");

            migrationBuilder.RenameColumn(
                name: "EventId",
                table: "Booking",
                newName: "EventID");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Booking",
                newName: "ID");

            migrationBuilder.RenameIndex(
                name: "IX_Booking_EventId",
                table: "Booking",
                newName: "IX_Booking_EventID");

            migrationBuilder.AlterColumn<int>(
                name: "UserID",
                table: "Booking",
                type: "int",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "EventID",
                table: "Booking",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Adress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Booking_UserID",
                table: "Booking",
                column: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Event_EventID",
                table: "Booking",
                column: "EventID",
                principalTable: "Event",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_User_UserID",
                table: "Booking",
                column: "UserID",
                principalTable: "User",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Booking_Event_EventID",
                table: "Booking");

            migrationBuilder.DropForeignKey(
                name: "FK_Booking_User_UserID",
                table: "Booking");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropIndex(
                name: "IX_Booking_UserID",
                table: "Booking");

            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "Booking",
                newName: "UserId");

            migrationBuilder.RenameColumn(
                name: "EventID",
                table: "Booking",
                newName: "EventId");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Booking",
                newName: "Id");

            migrationBuilder.RenameIndex(
                name: "IX_Booking_EventID",
                table: "Booking",
                newName: "IX_Booking_EventId");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Booking",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EventId",
                table: "Booking",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Booking_Event_EventId",
                table: "Booking",
                column: "EventId",
                principalTable: "Event",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
