using PZ_13.Models;
using PZ_13.Services;

namespace PZ_13.ViewModels;

public class TicketEditViewModel : ViewModelBase
{
    private readonly int ticketId;
    private readonly ITicketStore store;
    private readonly IDialogService dialogs;
    private string subject;
    private string department;

    public TicketEditViewModel(Ticket? ticket, ITicketStore store, IDialogService dialogs)
    {
        this.store = store;
        this.dialogs = dialogs;
        ticketId = ticket?.Id ?? 0;
        // Копируем значения в форму, чтобы отмена не меняла исходную заявку.
        subject = ticket?.Subject ?? "";
        department = ticket?.Department ?? "";
        Priority = ticket?.Priority ?? "Средняя";
        IsResolved = ticket?.IsResolved ?? false;
        SaveCommand = new RelayCommand(Save, CanSave);
        BackCommand = new RelayCommand(() => CloseRequested?.Invoke(false));
    }

    public event Action<bool>? CloseRequested;

    public string CancelText => ticketId == 0 ? "Отмена" : "Назад";
    public string Title => ticketId == 0 ? "Новая заявка" : "Редактирование заявки";
    public string[] Priorities { get; } = ["Низкая", "Средняя", "Высокая"];
    public string Priority { get; set; }
    public bool IsResolved { get; set; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand BackCommand { get; }

    public string Subject
    {
        get => subject;
        set
        {
            subject = value;
            Notify();
            SaveCommand.Refresh();
        }
    }

    public string Department
    {
        get => department;
        set
        {
            department = value;
            Notify();
            SaveCommand.Refresh();
        }
    }

    private bool CanSave()
    {
        return !string.IsNullOrWhiteSpace(Subject) && !string.IsNullOrWhiteSpace(Department);
    }

    private void Save()
    {
        try
        {
            store.Save(new Ticket
            {
                Id = ticketId,
                Subject = Subject.Trim(),
                Department = Department.Trim(),
                Priority = Priority,
                IsResolved = IsResolved
            });
        }
        catch (Exception ex)
        {
            dialogs.ShowError($"Не удалось сохранить заявку.\n{ex.Message}");
            return;
        }

        // Закрываем форму только после успешной записи.
        CloseRequested?.Invoke(true);
    }
}
