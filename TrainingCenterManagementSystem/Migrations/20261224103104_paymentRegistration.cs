using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingCenterManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class paymentRegistration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PaymentId",
                table: "Registrations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RegistrationId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_RegistrationId",
                table: "Payments",
                column: "RegistrationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Registrations_RegistrationId",
                table: "Payments",
                column: "RegistrationId",
                principalTable: "Registrations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Registrations_RegistrationId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_RegistrationId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "PaymentId",
                table: "Registrations");

            migrationBuilder.DropColumn(
                name: "RegistrationId",
                table: "Payments");
        }
    }
}
