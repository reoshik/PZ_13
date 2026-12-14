using System.Collections.ObjectModel;
using PZ_13.Models;
using PZ_13.Services;

namespace PZ_13.ViewModels;

public class TicketListViewModel : ViewModelBase
{
    private readonly ITicketStore store;
    private readonly IDialogService dialogs;
    private Ticket? selectedTicket;

    public TicketListViewModel(ITicketStore store, IDialogService dialogs, Action<Ticket?> openEditor)
    {
        this.store = store;
        this.dialogs = dialogs;
        AddCommand = new RelayCommand(() => openEditor(null));
        EditCommand = new RelayCommand(() => openEditor(SelectedTicket), () => SelectedTicket != null);
        DeleteCommand = new RelayCommand(Delete, () => SelectedTicket != null);
    }

    public ObservableCollection<Ticket> Tickets { get; } = new();
    public int OpenCount => Tickets.Count(ticket => !ticket.IsResolved);
    public double ResolvedPercent => Tickets.Count == 0 ? 0 : 100.0 * (Tickets.Count - OpenCount) / Tickets.Count;

    public Ticket? SelectedTicket
    {
        get => selectedTicket;
        set
        {
            selectedTicket = value;
            Notify();
            EditCommand.Refresh();
            DeleteCommand.Refresh();
        }
    }

    public RelayCommand AddCommand { get; }
    public RelayCommand EditCommand { get; }
    public RelayCommand DeleteCommand { get; }

    public void Reload()
    {
        // Сначала читаем данные, чтобы сохранить текущий список при ошибке запроса.
        var tickets = store.GetAll();
        SelectedTicket = null;
        Tickets.Clear();
        foreach (var ticket in tickets)
            Tickets.Add(ticket);

        RefreshStatistics();
    }

    private void Delete()
    {
        var ticket = SelectedTicket;
        if (ticket == null || !dialogs.Confirm($"Удалить заявку «{ticket.Subject}»?"))
            return;

        try
        {
            store.Delete(ticket);
        }
        catch (Exception ex)
        {
            dialogs.ShowError($"Не удалось удалить заявку.\n{ex.Message}");
            return;
        }

        Tickets.Remove(ticket);
        SelectedTicket = null;
        RefreshStatistics();
    }

    private void RefreshStatistics()
    {
        Notify(nameof(OpenCount));
        Notify(nameof(ResolvedPercent));
    }
}
