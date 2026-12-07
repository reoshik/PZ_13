using Microsoft.EntityFrameworkCore;
using PZ_13.Models;

namespace PZ_13.Services;

public class TicketStore(DbContextOptions<TicketDbContext> options)
{
    public void Initialize()
    {
        using var db = new TicketDbContext(options);
        db.Database.Migrate();
    }

    public List<Ticket> GetAll()
    {
        using var db = new TicketDbContext(options);
        return db.Tickets.AsNoTracking().OrderBy(ticket => ticket.Id).ToList();
    }

    public void Save(Ticket ticket)
    {
        using var db = new TicketDbContext(options);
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
