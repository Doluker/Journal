using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalWPF.ViewModels.Auth;
using JournalWPF.ViewModels.Components;
using JournalWPF.ViewModels.Handlers;
using System;
using System.Collections.Generic;
using System.Windows;

namespace JournalWPF.ViewModels
{
    public class MainViewModel : ObservableObject, IWindowControl
    {
        private readonly IWindowSettingsService _windowSettingsService;
        private readonly INavigationService _navigationService;

        public bool IsAuthPage =>
            CurrentViewModel is LoginViewModel ||
            CurrentViewModel is RegisterViewModel;

        public bool IsJournalPage =>
            CurrentViewModel is not LoginViewModel &&
            CurrentViewModel is not RegisterViewModel;

        private int _currentWindowHeight;
        // Текущая физическая высота главного окна приложения в пикселях
        public int CurrentWindowHeight
        {
            get => _currentWindowHeight;
            set => SetProperty(ref _currentWindowHeight, value);
        }

        private int _currentWindowWidth;
        // Текущая физическая ширина главного окна приложения в пикселях
        public int CurrentWindowWidth
        {
            get => _currentWindowWidth;
            set => SetProperty(ref _currentWindowWidth, value);
        }

        private WindowState _currentWindowState;
        // Состояние окна WPF (Normal / Maximized / Minimized)
        public WindowState CurrentWindowState
        {
            get => _currentWindowState;
            set => SetProperty(ref _currentWindowState, value);
        }

        private double _windowTop;
        // Координата положения верхней границы окна на экране монитора
        public double WindowTop
        {
            get => _windowTop;
            set => SetProperty(ref _windowTop, value);
        }

        private double _windowLeft;
        // Координата положения левой границы окна на экране монитора
        public double WindowLeft
        {
            get => _windowLeft;
            set => SetProperty(ref _windowLeft, value);
        }

        private string _sidebarPosition;
        // Текущее расположение бокового меню, синхронизированное с файлом настроек пользователя
        public string SidebarPosition
        {
            get => _sidebarPosition;
            set => SetProperty(ref _sidebarPosition, value);
        }

        public HeaderBarViewModel HeaderVM { get; }
        public SidebarViewModel SidebarVM { get; }

        // Активный в данный момент экран (View), отображаемый в ContentControl основного окна
        public object CurrentViewModel => _navigationService.CurrentView;

        public MainViewModel(
            IWindowSettingsService windowSettingsService,
            INavigationService navigationService,
            IEnumerable<IEventHandler> handlers,
            HeaderBarViewModel headerVM,
            SidebarViewModel sidebarVM)
        {
            _windowSettingsService = windowSettingsService;
            _navigationService = navigationService;
            HeaderVM = headerVM;
            SidebarVM = sidebarVM;

            // Подписка на изменение состояния навигатора для своевременного обновления структуры макета
            _navigationService.OnViewChanged += () => {
                OnPropertyChanged(nameof(CurrentViewModel));
                OnPropertyChanged(nameof(IsAuthPage));
                OnPropertyChanged(nameof(IsJournalPage));
            };

            // Автоматическая регистрация всех обработчиков событий и логики роутинга в системе
            foreach (var handler in handlers)
            {
                handler.Subscribe(this);
            }

            _windowSettingsService.Initialize(this);
            _navigationService.NavigateTo<LoginViewModel>();
        }
    }
}