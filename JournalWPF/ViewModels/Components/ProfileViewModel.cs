using JournalWPF.Core;
using JournalDTO.DTOs.Users;
using JournalWPF.Data.Interfaces;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Components
{
    public class ProfileViewModel : ObservableObject
    {
        private BaseProfileDTO _user;
        private readonly INotificationManager _notificationManager;

        public ICommand ChangePasswordCommand { get; }
        public event Action<string, string> ChangePasswordEvent;

        // Данные текущего профиля авторизованного пользователя
        public BaseProfileDTO User
        {
            get => _user;
            set
            {
                if (SetProperty(ref _user, value))
                {
                    OnPropertyChanged(nameof(DisplayRole));
                    OnPropertyChanged(nameof(Initials));
                }
            }
        }

        public string DisplayRole => User != null ? GetNameRole(User.Role) : "Гость";
        public string Initials => !string.IsNullOrEmpty(User?.FullName) ? User.FullName[0].ToString().ToUpper() : "?";

        public ProfileViewModel(INotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
            ChangePasswordCommand = new RelayCommand(ExecuteChangePassword);
        }

        // Инициализация ВьюМодели переданным объектом профиля пользователя
        public void GetProfile(BaseProfileDTO user)
        {
            if (user != null)
            {
                User = user;
            }
        }

        // Поиск элементов PasswordBox в контейнере, валидация и отправка события смены пароля
        private void ExecuteChangePassword(object parameter)
        {
            if (parameter is StackPanel container)
            {
                var pbOld = container.FindName("pbOldPassword") as PasswordBox;
                var pbNew = container.FindName("pbNewPassword") as PasswordBox;
                var pbVerify = container.FindName("pbVerifyPassword") as PasswordBox;

                if (pbOld == null || pbNew == null || pbVerify == null) return;

                if (string.IsNullOrWhiteSpace(pbOld.Password) ||
                    string.IsNullOrWhiteSpace(pbNew.Password) ||
                    string.IsNullOrWhiteSpace(pbVerify.Password))
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Внимание",
                        Message = "Пожалуйста, заполните все поля.",
                        Type = NotificationType.Warning
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    return;
                }

                if (pbNew.Password != pbVerify.Password)
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Новый пароль и подтверждение не совпадают!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    return;
                }

                try
                {
                    ChangePasswordEvent?.Invoke(pbOld.Password, pbNew.Password);
                    pbOld.Clear();
                    pbNew.Clear();
                    pbVerify.Clear();

                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Пароль успешно изменен.",
                        Type = NotificationType.Success
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
                catch
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Не удалось сменить пароль!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            }
        }

        // Локальный маппинг системного наименования роли бэкенда в понятный человекочитаемый вид
        private string GetNameRole(string role) => role switch
        {
            "Admin" => "Администратор",
            "Teacher" => "Преподаватель",
            "Student" => "Студент",
            "Curator" => "Куратор",
            _ => role ?? "Гость"
        };
    }
}