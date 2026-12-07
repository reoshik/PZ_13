using Microsoft.EntityFrameworkCore;
using PZ_13.Models;

namespace PZ_13.Services;

public class TicketDbContext(DbContextOptions<TicketDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ticket>().HasData(
            new Ticket { Id = 1, Subject = "Не печатает принтер", Department = "Бухгалтерия", Priority = "Средняя" },
            new Ticket { Id = 2, Subject = "Нет доступа к сети", Department = "Отдел продаж", Priority = "Высокая" },
            new Ticket { Id = 3, Subject = "Сброс пароля", Department = "Отдел кадров", Priority = "Низкая", IsResolved = true },
            new Ticket { Id = 4, Subject = "Настройка почты", Department = "Бухгалтерия", Priority = "Средняя", IsResolved = true });
    }
}
