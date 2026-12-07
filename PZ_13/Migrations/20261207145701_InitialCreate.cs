using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PZ_13.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // An earlier version created this same table using EnsureCreated().
            // Keep its rows and let EF record the migration in its history.
            migrationBuilder.Sql("""
                IF OBJECT_ID(N'Tickets', N'U') IS NULL
                BEGIN
                    CREATE TABLE [Tickets] (
                        [Id] int NOT NULL IDENTITY(1,1) CONSTRAINT [PK_Tickets] PRIMARY KEY,
                        [Subject] nvarchar(max) NOT NULL,
                        [Department] nvarchar(max) NOT NULL,
                        [Priority] nvarchar(max) NOT NULL,
                        [IsResolved] bit NOT NULL
                    );

                    SET IDENTITY_INSERT [Tickets] ON;
                    INSERT INTO [Tickets] ([Id], [Subject], [Department], [Priority], [IsResolved])
                    VALUES
                        (1, N'Не печатает принтер', N'Бухгалтерия', N'Средняя', 0),
                        (2, N'Нет доступа к сети', N'Отдел продаж', N'Высокая', 0),
                        (3, N'Сброс пароля', N'Отдел кадров', N'Низкая', 1),
                        (4, N'Настройка почты', N'Бухгалтерия', N'Средняя', 1);
                    SET IDENTITY_INSERT [Tickets] OFF;
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");
        }
    }
}
