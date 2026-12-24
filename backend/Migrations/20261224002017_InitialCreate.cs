using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "booking_number_seq",
                startValue: 1000L);

            migrationBuilder.CreateTable(
                name: "events",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    starts_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_events", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    login = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                    table.CheckConstraint("ck_users_role", "role IN ('Administrator','Cashier','Manager')");
                });

            migrationBuilder.CreateTable(
                name: "bookings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValueSql: "('BR-' || nextval('booking_number_seq')::text)"),
                    title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    event_id = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "New"),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                    assignee_user_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bookings", x => x.id);
                    table.CheckConstraint("ck_bookings_description", "char_length(btrim(description)) BETWEEN 10 AND 500");
                    table.CheckConstraint("ck_bookings_status", "status IN ('New','InProgress','Closed','Cancelled')");
                    table.CheckConstraint("ck_bookings_title", "char_length(btrim(title)) BETWEEN 5 AND 80");
                    table.ForeignKey(
                        name: "FK_bookings_events_event_id",
                        column: x => x.event_id,
                        principalTable: "events",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bookings_users_assignee_user_id",
                        column: x => x.assignee_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_bookings_users_created_by_user_id",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "events",
                columns: new[] { "id", "name", "starts_at" },
                values: new object[,]
                {
                    { 1, "Вечерний спектакль", new DateTime(2027, 1, 15, 16, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, "Джазовый концерт", new DateTime(2027, 1, 18, 17, 0, 0, 0, DateTimeKind.Utc) },
                    { 3, "Классический концерт", new DateTime(2027, 1, 23, 15, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "login", "password_hash", "role" },
                values: new object[,]
                {
                    { 1, "admin", "!", "Administrator" },
                    { 2, "cashier", "!", "Cashier" },
                    { 3, "cashier2", "!", "Cashier" },
                    { 4, "manager", "!", "Manager" }
                });

            migrationBuilder.InsertData(
                table: "bookings",
                columns: new[] { "id", "assignee_user_id", "created_at", "created_by_user_id", "description", "event_id", "number", "status", "title" },
                values: new object[,]
                {
                    { 1, null, new DateTime(2026, 12, 1, 7, 0, 0, 0, DateTimeKind.Utc), 1, "Два места рядом на вечернем спектакле.", 1, "BR-0001", "New", "Бронь на вечер спектакля" },
                    { 2, 2, new DateTime(2026, 12, 2, 8, 0, 0, 0, DateTimeKind.Utc), 1, "Один билет, предпочтительно партер.", 2, "BR-0002", "InProgress", "Бронь на джазовый концерт" },
                    { 3, 2, new DateTime(2026, 12, 3, 9, 0, 0, 0, DateTimeKind.Utc), 1, "Два билета на классический концерт.", 3, "BR-0003", "Closed", "Бронь на классический концерт" },
                    { 4, 3, new DateTime(2026, 12, 4, 10, 0, 0, 0, DateTimeKind.Utc), 1, "Посетитель перенёс свой визит.", 1, "BR-0004", "Cancelled", "Отменённая бронь на спектакль" }
                });

            migrationBuilder.CreateIndex(
                name: "bookings_assignee_user_id_idx",
                table: "bookings",
                column: "assignee_user_id");

            migrationBuilder.CreateIndex(
                name: "bookings_created_by_user_id_idx",
                table: "bookings",
                column: "created_by_user_id");

            migrationBuilder.CreateIndex(
                name: "bookings_event_id_idx",
                table: "bookings",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "bookings_number_key",
                table: "bookings",
                column: "number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "bookings_status_idx",
                table: "bookings",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "users_login_key",
                table: "users",
                column: "login",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bookings");

            migrationBuilder.DropTable(
                name: "events");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropSequence(
                name: "booking_number_seq");
        }
    }
}
