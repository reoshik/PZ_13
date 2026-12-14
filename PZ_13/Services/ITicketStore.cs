using PZ_13.Models;

namespace PZ_13.Services;

public interface ITicketStore
{
    List<Ticket> GetAll();
    void Save(Ticket ticket);
    void Delete(Ticket ticket);
}
