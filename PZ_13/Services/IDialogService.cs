using PZ_13.ViewModels;

namespace PZ_13.Services;

public interface IDialogService
{
    bool ShowCreateTicketDialog(TicketEditViewModel viewModel);
    bool Confirm(string message);
    void ShowError(string message);
}
