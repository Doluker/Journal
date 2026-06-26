using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Auth
{
    public class RegisterViewModel : ObservableObject
    {
        private readonly ICommonService _commonService;
        private readonly INotificationManager _notificationManager;

        public Action<RegisterRequestDTO> RegisterSuccessful;
        public ICommand RegisterCommand { get; }

        private RegisterRequestDTO _user = new();
        // Объект с данными регистрируемого пользователя для привязки к текстовым полям формы
        public RegisterRequestDTO User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }

        private ObservableCollection<GroupDTO> _groups;
        // Список учебных групп для заполнения выпадающего списка выбора группы студента
        public ObservableCollection<GroupDTO> Groups
        {
            get => _groups ?? (_groups = new ObservableCollection<GroupDTO>());
            set => SetProperty(ref _groups, value);
        }

        // Адаптер-свойство для преобразования типа DateOnly из DTO в стандартный DateTime? для WPF DatePicker
        public DateTime? SelectedBirthday
        {
            get
            {
                if (User == null || User.Birthday == default) return null;
                return User.Birthday.ToDateTime(TimeOnly.MinValue);
            }
            set
            {
                if (User != null)
                {
                    if (value.HasValue)
                    {
                        User.Birthday = DateOnly.FromDateTime(value.Value);
                    }
                    else
                    {
                        User.Birthday = default;
                    }

                    OnPropertyChanged(nameof(SelectedBirthday));
                    CommandManager.InvalidateRequerySuggested();
                }
            }
        }

        public RegisterViewModel(ICommonService commonService, INotificationManager notificationManager)
        {
            _commonService = commonService;
            _notificationManager = notificationManager;

            User.Role = "Student";
            RegisterCommand = new RelayCommand(ExecuteRegister, CanExecuteRegister);
        }

        // Асинхронное получение списка существующих групп для выпадающего списка
        public async Task LoadGroups()
        {
            var loadedGroups = await _commonService.GetGroupsAsync();
            Groups = new ObservableCollection<GroupDTO>(loadedGroups);
        }

        // Валидация совпадения, длины паролей и вызов события успешной регистрации
        private async void ExecuteRegister(object parameter)
        {
            var container = parameter as FrameworkElement;
            if (container == null) return;

            var passwordBox = container.FindName("pbPassword") as PasswordBox;
            var verifyPasswordBox = container.FindName("pbVerifyPassword") as PasswordBox;

            if (passwordBox?.Password.Length < 8)
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Внимание",
                    Message = "Пароль слишком короткий! Минимальная длина — 8 символов.",
                    Type = NotificationType.Warning
                }, expirationTime: TimeSpan.FromSeconds(5));
                return;
            }

            if (passwordBox != null && verifyPasswordBox != null && passwordBox.Password == verifyPasswordBox.Password)
            {
                User.Password = passwordBox.Password;
                RegisterSuccessful?.Invoke(User);
            }
            else
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Введенные пароли не совпадают!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Проверка заполнения всех обязательных полей анкеты перед отправкой данных формы
        private bool CanExecuteRegister(object parameter)
        {
            var container = parameter as FrameworkElement;
            if (container == null) return false;

            var password = container.FindName("pbPassword") as PasswordBox;
            var verifyPassword = container.FindName("pbVerifyPassword") as PasswordBox;

            return !string.IsNullOrEmpty(User.Surname) &&
                   !string.IsNullOrEmpty(User.Name) &&
                   !string.IsNullOrEmpty(User.Login) &&
                   !string.IsNullOrEmpty(User.Phone) &&
                   User.Birthday != default(DateOnly) &&
                   User.GroupId != null &&
                   password?.Password.Length > 0 &&
                   verifyPassword?.Password.Length > 0;
        }
    }
}