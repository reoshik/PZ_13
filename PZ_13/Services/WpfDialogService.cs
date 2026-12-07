using System.Windows;
using PZ_13.ViewModels;
using PZ_13.Views;

namespace PZ_13.Services;

public class WpfDialogService : IDialogService
{
    public bool ShowCreateTicketDialog(TicketEditViewModel viewModel)
    {
        var dialog = new Window
        {
            Owner = Application.Current.MainWindow,
            Title = viewModel.Title,
            Width = 500,
            SizeToContent = SizeToContent.Height,
            ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new TicketEditView { DataContext = viewModel, Margin = new Thickness(20) }
        };
        void Close(bool saved) => dialog.DialogResult = saved;

        viewModel.CloseRequested += Close;
        try
        {
            return dialog.ShowDialog() == true;
        }
        finally
        {
            viewModel.CloseRequested -= Close;
        }
    }

    public bool Confirm(string message)
    {
        return MessageBox.Show(Application.Current.MainWindow, message, "Удаление заявки",
            MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes;
    }

    public void ShowError(string message)
    {
        if (Application.Current.MainWindow is { IsVisible: true } owner)
            MessageBox.Show(owner, message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        else
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
    }
}
