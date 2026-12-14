using PZ_13.Models;
using PZ_13.Services;

namespace PZ_13.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly ITicketStore store;
    private readonly IDialogService dialogs;
    private readonly TicketListViewModel list;
    private ViewModelBase currentViewModel;

    public MainViewModel(ITicketStore store, IDialogService dialogs)
    {
        this.store = store;
        this.dialogs = dialogs;
        list = new TicketListViewModel(store, dialogs, OpenEditor);
        currentViewModel = list;
        BackCommand = new RelayCommand(() => ShowList(), () => CurrentViewModel != list);
        list.Reload();
    }

    public ViewModelBase CurrentViewModel
    {
        get => currentViewModel;
        private set
        {
            currentViewModel = value;
            Notify();
            BackCommand.Refresh();
        }
    }

    public RelayCommand BackCommand { get; }

    private void OpenEditor(Ticket? ticket)
    {
        var editor = new TicketEditViewModel(ticket, store, dialogs);
        // Добавление открывает диалог, а редактирование переключает экран.
        if (ticket == null)
        {
            if (dialogs.ShowCreateTicketDialog(editor))
                ShowList(reload: true);

            return;
        }

        editor.CloseRequested += saved => ShowList(saved);
        CurrentViewModel = editor;
    }

    private void ShowList(bool reload = false)
    {
        CurrentViewModel = list;
        if (!reload)
            return;

        try
        {
            list.Reload();
        }
        catch (Exception ex)
        {
            dialogs.ShowError($"Изменения сохранены, но список не обновился.\n{ex.Message}");
        }
    }
}
