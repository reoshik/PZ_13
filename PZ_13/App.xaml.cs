using System.Windows;
using PZ_13.Services;
using PZ_13.ViewModels;

namespace PZ_13;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var options = TicketDbContextFactory.CreateOptions();
        var store = new TicketStore(options);
        var dialogs = new WpfDialogService();

        MainViewModel viewModel;
        try
        {
            store.Initialize();
            viewModel = new MainViewModel(store, dialogs);
        }
        catch (Exception ex)
        {
            dialogs.ShowError($"Не удалось открыть базу заявок. Проверьте подключение к SQL Server.\n{ex.Message}");
            Shutdown(1);
            return;
        }

        MainWindow = new MainWindow { DataContext = viewModel };
        MainWindow.Show();
    }
}
