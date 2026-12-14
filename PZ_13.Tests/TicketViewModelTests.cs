using Moq;
using PZ_13.Models;
using PZ_13.Services;
using PZ_13.ViewModels;

namespace PZ_13.Tests;

public class TicketViewModelTests
{
    private readonly Mock<ITicketStore> store = new();
    private readonly Mock<IDialogService> dialogs = new();

    [Theory]
    [InlineData("", "ИТ", false)]
    [InlineData("   ", "ИТ", false)]
    [InlineData("Сбой", "", false)]
    [InlineData("Сбой", "ИТ", true)]
    public void SaveCommandChecksRequiredFields(string subject, string department, bool expected)
    {
        // Arrange. Подставляем значения из InlineData.
        var vm = new TicketEditViewModel(null, store.Object, dialogs.Object);
        vm.Subject = subject;
        vm.Department = department;

        // Assert. Проверяем, доступна ли кнопка «Сохранить».
        Assert.Equal(expected, vm.SaveCommand.CanExecute(null));
    }

    [Fact]
    public void SavePersistsTrimmedInputAndClosesEditor()
    {
        var vm = new TicketEditViewModel(null, store.Object, dialogs.Object)
        {
            Subject = " Сбой ",
            Department = " ИТ "
        };
        bool? saved = null;
        vm.CloseRequested += result => saved = result;

        vm.SaveCommand.Execute(null);

        store.Verify(s => s.Save(It.Is<Ticket>(t =>
            t.Id == 0 && t.Subject == "Сбой" && t.Department == "ИТ")), Times.Once);
        Assert.True(saved);
    }

    [Fact]
    public void SaveFailureShowsErrorAndKeepsEditorOpen()
    {
        // Arrange. Moq имитирует отказ базы при сохранении.
        store.Setup(s => s.Save(It.IsAny<Ticket>())).Throws(new InvalidOperationException("Ошибка БД"));
        var vm = new TicketEditViewModel(null, store.Object, dialogs.Object)
        {
            Subject = "Сбой",
            Department = "ИТ"
        };
        bool closed = false;
        vm.CloseRequested += _ => closed = true;

        vm.SaveCommand.Execute(null);

        // Assert. Ошибка показана, а форма остаётся открытой.
        dialogs.Verify(d => d.ShowError(It.Is<string>(s => s.Contains("Ошибка БД"))), Times.Once);
        Assert.False(closed);
    }

    [Fact]
    public void EditingKeepsTicketId()
    {
        var ticket = new Ticket { Id = 7, Subject = "Сбой", Department = "ИТ" };
        var vm = new TicketEditViewModel(ticket, store.Object, dialogs.Object);
        vm.IsResolved = true;

        vm.SaveCommand.Execute(null);

        store.Verify(s => s.Save(It.Is<Ticket>(t => t.Id == 7 && t.IsResolved)), Times.Once);
        Assert.False(ticket.IsResolved);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(3, 1, 25)]
    [InlineData(0, 2, 100)]
    public void ReloadCalculatesStatistics(int open, int resolved, double percent)
    {
        // Включаем пустой список, смешанный список и только решённые заявки.
        var tickets = Enumerable.Range(0, open + resolved)
            .Select(index => new Ticket { IsResolved = index >= open }).ToList();
        store.Setup(s => s.GetAll()).Returns(tickets);
        var vm = new TicketListViewModel(store.Object, dialogs.Object, _ => { });

        vm.Reload();

        Assert.Equal(open, vm.OpenCount);
        Assert.Equal(percent, vm.ResolvedPercent);
        store.Verify(s => s.GetAll(), Times.Once);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DeleteRespectsConfirmation(bool confirmed)
    {
        var ticket = new Ticket { Id = 1, Subject = "Сбой" };
        store.Setup(s => s.GetAll()).Returns([ticket]);
        // Задаём ответ пользователя без открытия настоящего окна.
        dialogs.Setup(d => d.Confirm(It.IsAny<string>())).Returns(confirmed);
        var vm = new TicketListViewModel(store.Object, dialogs.Object, _ => { });
        vm.Reload();
        Assert.False(vm.DeleteCommand.CanExecute(null));
        vm.SelectedTicket = ticket;

        vm.DeleteCommand.Execute(null);

        store.Verify(s => s.Delete(ticket), confirmed ? Times.Once() : Times.Never());
        Assert.Equal(confirmed ? 0 : 1, vm.Tickets.Count);
    }

    [Fact]
    public void AddThroughDialogRefreshesList()
    {
        var ticket = new Ticket { Id = 1, Subject = "Сбой", Department = "ИТ" };
        store.SetupSequence(s => s.GetAll()).Returns([]).Returns([ticket]);
        dialogs.Setup(d => d.ShowCreateTicketDialog(It.IsAny<TicketEditViewModel>()))
            .Callback<TicketEditViewModel>(editor =>
            {
                editor.Subject = ticket.Subject;
                editor.Department = ticket.Department;
                editor.SaveCommand.Execute(null);
            })
            .Returns(true);
        var vm = new MainViewModel(store.Object, dialogs.Object);
        var list = Assert.IsType<TicketListViewModel>(vm.CurrentViewModel);

        // Act. Запускаем ту же команду, что и кнопка «Добавить».
        list.AddCommand.Execute(null);

        // Assert. Список показывает заявку, которую вернул сервис после сохранения.
        Assert.Same(ticket, Assert.Single(list.Tickets));
        store.Verify(s => s.Save(It.Is<Ticket>(t => t.Subject == ticket.Subject)), Times.Once);
    }
}
