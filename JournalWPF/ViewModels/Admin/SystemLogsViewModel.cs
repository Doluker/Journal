using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Admin;
using JournalDTO.DTOs.Common;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Admin
{
    public class SystemLogsViewModel : ObservableObject
    {
        private readonly IAdminService _adminService;
        private readonly INotificationManager _notificationManager;

        // Коллекция записей системного аудита для вывода в интерфейсе администратора
        public ObservableCollection<LogDTO> Logs { get; set; } = new();

        private int _totalLogsCount;
        // Общее количество загруженных и отображаемых в данный момент логов
        public int TotalLogsCount
        {
            get => _totalLogsCount;
            set => SetProperty(ref _totalLogsCount, value);
        }

        public ICommand RefreshLogsCommand { get; }
        public ICommand ClearLogsCommand { get; }

        public SystemLogsViewModel(IAdminService adminService, INotificationManager notificationManager)
        {
            _adminService = adminService;
            _notificationManager = notificationManager;

            RefreshLogsCommand = new RelayCommand(async _ => await LoadLogsAsync());
            ClearLogsCommand = new RelayCommand(async _ => await ClearLogsAsync());
        }

        // Асинхронное получение списка логов с бэкенда и обновление счетчика записей
        public async Task LoadLogsAsync()
        {
            try
            {
                var logsList = await _adminService.GetLogsAsync();
                Logs.Clear();
                foreach (var log in logsList)
                {
                    Logs.Add(log);
                }
                TotalLogsCount = Logs.Count;
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить системные логи!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Запрос подтверждения у администратора и полное каскадное удаление логов из базы данных
        private async Task ClearLogsAsync()
        {
            var result = MessageBox.Show("Вы уверены, что хотите полностью очистить таблицу логов в базе данных?",
                "Предупреждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var success = await _adminService.ClearLogsAsync();
                if (success)
                {
                    Logs.Clear();
                    TotalLogsCount = 0;

                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Логи системы успешно стёрты.",
                        Type = NotificationType.Success
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            }
        }
    }
}