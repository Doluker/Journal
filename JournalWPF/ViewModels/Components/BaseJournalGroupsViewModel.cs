using JournalDTO.DTOs.Common;
using JournalWPF.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Input;
using Notifications.Wpf;

public abstract class BaseJournalGroupsViewModel : ObservableObject
{
    private List<GroupDTO> _groups;
    // Коллекция учебных групп, доступных текущему пользователю для просмотра журнала
    public List<GroupDTO> Groups
    {
        get => _groups;
        set => SetProperty(ref _groups, value);
    }

    public ICommand OpenJournalCommand { get; }
    public event Action<GroupDTO> OpenJournalEvent;

    protected readonly INotificationManager _notificationManager;

    public BaseJournalGroupsViewModel(INotificationManager notificationManager)
    {
        _notificationManager = notificationManager;

        OpenJournalCommand = new RelayCommand(p =>
        {
            if (p is GroupDTO group) OpenJournalEvent?.Invoke(group);
        });
    }

    // Абстрактный метод получения групп, специфичный для конкретной роли (преподаватель/куратор)
    protected abstract Task<List<GroupDTO>> FetchGroupsAsync();

    // Шаблонный метод жизненного цикла для безопасного асинхронного вызова загрузки и обработки ошибок
    public async Task LoadGroupsAsync()
    {
        try
        {
            var data = await FetchGroupsAsync();
            Groups = data ?? new List<GroupDTO>();
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Ошибка: {ex.Message}");

            _notificationManager.Show(new NotificationContent
            {
                Title = "Ошибка",
                Message = "Не удалось загрузить список групп журнала!",
                Type = NotificationType.Error
            }, expirationTime: TimeSpan.FromSeconds(5));
        }
    }
}