using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IoTSensor.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnableTimescaleDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_alerts_sensor_measurements_measurement_id",
                table: "alerts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_sensor_measurements",
                table: "sensor_measurements");

            migrationBuilder.RenameIndex(
                name: "IX_alerts_measurement_id",
                table: "alerts",
                newName: "ix_alerts_measurement_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_sensor_measurements",
                table: "sensor_measurements",
                columns: new[] { "id", "measured_at" });

            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS timescaledb;");
            migrationBuilder.Sql(
                "SELECT create_hypertable('sensor_measurements', by_range('measured_at'), migrate_data => true, if_not_exists => true);");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_sensor_measurements",
                table: "sensor_measurements");

            migrationBuilder.RenameIndex(
                name: "ix_alerts_measurement_id",
                table: "alerts",
                newName: "IX_alerts_measurement_id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_sensor_measurements",
                table: "sensor_measurements",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_alerts_sensor_measurements_measurement_id",
                table: "alerts",
                column: "measurement_id",
                principalTable: "sensor_measurements",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
