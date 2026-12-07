namespace PZ_13.Models;

public class Ticket
{
    public int Id { get; set; }
    public string Subject { get; set; } = "";
    public string Department { get; set; } = "";
    public string Priority { get; set; } = "Средняя";
    public bool IsResolved { get; set; }
}
