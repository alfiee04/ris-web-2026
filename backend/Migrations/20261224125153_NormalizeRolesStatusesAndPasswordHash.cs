using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeRolesStatusesAndPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "ck_users_role",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "ck_bookings_status",
                table: "bookings");

            // Отказ вместо неявного усечения, если в базе когда-либо были нестандартные длинные хеши.
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM users WHERE char_length(password_hash) > 256) THEN
                        RAISE EXCEPTION 'Existing password_hash exceeds 256 characters; migration stopped without truncation';
                    END IF;
                END $$;
                """);

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "users",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.CreateTable(
                name: "booking_statuses",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_booking_statuses", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    name = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.code);
                });

            migrationBuilder.InsertData(
                table: "booking_statuses",
                columns: new[] { "code", "name" },
                values: new object[,]
                {
                    { "Cancelled", "Отменена" },
                    { "Closed", "Билеты оформлены" },
                    { "InProgress", "В обработке" },
                    { "New", "Новая бронь" }
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "code", "name" },
                values: new object[,]
                {
                    { "Administrator", "Администратор" },
                    { "Cashier", "Кассир" },
                    { "Manager", "Руководитель" }
                });

            // Миграция заменяет только старые неактивные маркеры, а не пароли пользователей.
            migrationBuilder.Sql("UPDATE users SET password_hash = 'AQAAAAIAAYagAAAAEOH0jy0bFSieE855daLAH5bhqWyQhmeu3YzNbyXVelRf32sfiu2C53dn1q6pNOEsww==' WHERE id = 1 AND login = 'admin' AND password_hash = '!' ");
            migrationBuilder.Sql("UPDATE users SET password_hash = 'AQAAAAIAAYagAAAAEIPkWc/8VcAv8Pt3/ZV81m6dO9PMPi3EDlh74qjrYv0p6836RcquzMFq1Dp0szh4ig==' WHERE id = 2 AND login = 'cashier' AND password_hash = '!' ");
            migrationBuilder.Sql("UPDATE users SET password_hash = 'AQAAAAIAAYagAAAAEEMgYd2YimV7bPcDE3/N2z3aEOVUOIuWgKv0wEURi4zGg4Gs+urkd0H2xXTuWIqpCg==' WHERE id = 3 AND login = 'cashier2' AND password_hash = '!' ");
            migrationBuilder.Sql("UPDATE users SET password_hash = 'AQAAAAIAAYagAAAAECmEVtGLg6XFSu6wOyN28fMTVl1t5uUHoeLuf9fcsn0A8JR1alNUz6L8yWWoDaREAQ==' WHERE id = 4 AND login = 'manager' AND password_hash = '!' ");

            migrationBuilder.CreateIndex(
                name: "users_role_idx",
                table: "users",
                column: "role");

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_booking_statuses_status",
                table: "bookings",
                column: "status",
                principalTable: "booking_statuses",
                principalColumn: "code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_users_roles_role",
                table: "users",
                column: "role",
                principalTable: "roles",
                principalColumn: "code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bookings_booking_statuses_status",
                table: "bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_users_roles_role",
                table: "users");

            migrationBuilder.DropTable(
                name: "booking_statuses");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.DropIndex(
                name: "users_role_idx",
                table: "users");

            migrationBuilder.AlterColumn<string>(
                name: "password_hash",
                table: "users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256);

            // При откате сохраняем уже активированные хеши; только исходные seed-хеши возвращаем к историческому маркеру.
            migrationBuilder.Sql("UPDATE users SET password_hash = '!' WHERE id = 1 AND login = 'admin' AND password_hash = 'AQAAAAIAAYagAAAAEOH0jy0bFSieE855daLAH5bhqWyQhmeu3YzNbyXVelRf32sfiu2C53dn1q6pNOEsww==' ");
            migrationBuilder.Sql("UPDATE users SET password_hash = '!' WHERE id = 2 AND login = 'cashier' AND password_hash = 'AQAAAAIAAYagAAAAEIPkWc/8VcAv8Pt3/ZV81m6dO9PMPi3EDlh74qjrYv0p6836RcquzMFq1Dp0szh4ig==' ");
            migrationBuilder.Sql("UPDATE users SET password_hash = '!' WHERE id = 3 AND login = 'cashier2' AND password_hash = 'AQAAAAIAAYagAAAAEEMgYd2YimV7bPcDE3/N2z3aEOVUOIuWgKv0wEURi4zGg4Gs+urkd0H2xXTuWIqpCg==' ");
            migrationBuilder.Sql("UPDATE users SET password_hash = '!' WHERE id = 4 AND login = 'manager' AND password_hash = 'AQAAAAIAAYagAAAAECmEVtGLg6XFSu6wOyN28fMTVl1t5uUHoeLuf9fcsn0A8JR1alNUz6L8yWWoDaREAQ==' ");

            migrationBuilder.AddCheckConstraint(
                name: "ck_users_role",
                table: "users",
                sql: "role IN ('Administrator','Cashier','Manager')");

            migrationBuilder.AddCheckConstraint(
                name: "ck_bookings_status",
                table: "bookings",
                sql: "status IN ('New','InProgress','Closed','Cancelled')");
        }
    }
}
