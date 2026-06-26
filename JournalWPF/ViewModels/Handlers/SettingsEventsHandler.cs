using JournalWPF.Data.Interfaces;
using JournalWPF.Data.Services;
using JournalWPF.ViewModels.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JournalWPF.ViewModels.Handlers
{
    public class SettingsEventsHandler : IEventHandler
    {
        private readonly IWindowSettingsService _windowSettingsService;
        private readonly SettingsViewModel _settingsVM;

        public SettingsEventsHandler(IWindowSettingsService windowSettingsService, SettingsViewModel settingsVM)
        {
            _windowSettingsService = windowSettingsService;
            _settingsVM = settingsVM;
        }

        // Подписка на событие изменения визуальных настроек для их физического сохранения в JSON и перерисовки главного окна
        public void Subscribe(MainViewModel mainVM)
        {
            _settingsVM.SaveVisualSettingsEvent += (s) => {
                SettingsService.Save(s);
                _windowSettingsService.Initialize(mainVM);
            };
        }
    }
}