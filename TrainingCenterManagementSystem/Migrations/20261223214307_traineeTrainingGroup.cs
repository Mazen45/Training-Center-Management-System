using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingCenterManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class traineeTrainingGroup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TraineeId",
                table: "TrainingGroups",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TrainingGroupId",
                table: "Trainees",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "TraineeTrainingGroup",
                columns: table => new
                {
                    TraineesId = table.Column<int>(type: "int", nullable: false),
                    TrainingGroupsTrainingGroupId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TraineeTrainingGroup", x => new { x.TraineesId, x.TrainingGroupsTrainingGroupId });
                    table.ForeignKey(
                        name: "FK_TraineeTrainingGroup_Trainees_TraineesId",
                        column: x => x.TraineesId,
                        principalTable: "Trainees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TraineeTrainingGroup_TrainingGroups_TrainingGroupsTrainingGroupId",
                        column: x => x.TrainingGroupsTrainingGroupId,
                        principalTable: "TrainingGroups",
                        principalColumn: "TrainingGroupId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TraineeTrainingGroup_TrainingGroupsTrainingGroupId",
                table: "TraineeTrainingGroup",
                column: "TrainingGroupsTrainingGroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TraineeTrainingGroup");

            migrationBuilder.DropColumn(
                name: "TraineeId",
                table: "TrainingGroups");

            migrationBuilder.DropColumn(
                name: "TrainingGroupId",
                table: "Trainees");
        }
    }
}
