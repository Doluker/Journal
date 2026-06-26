using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalWPF.Data.Services;
using JournalDTO.DTOs.Auth;
using JournalWPF.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Components
{
    public class SettingsViewModel : ObservableObject
    {
        public ICommand SaveVisualSettingsCommand { get; }
        public Action<UserSettings> SaveVisualSettingsEvent;

        private UserSettings _userSettings = new();
        // Текущий объект конфигурации визуального отображения (разрешение, режим окна, позиция сайдбара)
        public UserSettings UserSettings
        {
            get => _userSettings;
            set => SetProperty(ref _userSettings, value);
        }

        public SettingsViewModel()
        {
            var settings = SettingsService.Load();
            UserSettings.WindowMode = settings.WindowMode ?? "Оконный";
            UserSettings.Resolution = settings.Resolution ?? "800x600";
            UserSettings.SidebarPosition = settings.SidebarPosition ?? "Left";

            SaveVisualSettingsCommand = new RelayCommand(ExecuteVisualSettings, _ => true);
        }

        // Клонирование текущих UI-настроек пользователя и запуск внешнего события для их сохранения/применения
        private void ExecuteVisualSettings(object parameter)
        {
            UserSettings userSettings = new UserSettings
            {
                SidebarPosition = UserSettings.SidebarPosition,
                Resolution = UserSettings.Resolution,
                WindowMode = UserSettings.WindowMode
            };

            SaveVisualSettingsEvent?.Invoke(userSettings);
        }
    }
}