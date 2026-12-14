using Microsoft.EntityFrameworkCore;
using PZ_13.Models;

namespace PZ_13.Services;

public class TicketStore(DbContextOptions<TicketDbContext> options) : ITicketStore
{
    public void Initialize()
    {
        using var db = new TicketDbContext(options);
        // Применяем миграции, которых ещё нет в истории базы.
        db.Database.Migrate();
    }

    public List<Ticket> GetAll()
    {
        using var db = new TicketDbContext(options);
        // Для показа списка EF не отслеживает изменения загруженных объектов.
        return db.Tickets.AsNoTracking().OrderBy(ticket => ticket.Id).ToList();
    }

    public void Save(Ticket ticket)
    {
        using var db = new TicketDbContext(options);
        // У новой заявки ключ появится после записи в базу.
        if (ticket.Id == 0)
            db.Tickets.Add(ticket);
        else
            db.Tickets.Update(ticket);

        db.SaveChanges();
    }

    public void Delete(Ticket ticket)
    {
        using var db = new TicketDbContext(options);
        db.Tickets.Remove(ticket);
        db.SaveChanges();
    }
}
