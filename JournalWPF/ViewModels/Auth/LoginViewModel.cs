using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Users;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalWPF.Data.Services;
using Notifications.Wpf;
using Notifications.Wpf.Controls;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Auth
{
    public class LoginViewModel : ObservableObject
    {
        private readonly IAuthService _authService;
        private readonly IUserSession _userSession;
        private readonly INotificationManager _notificationManager;
        public ICommand LoginCommand { get; }
        public event Action<RegisterRequestDTO> LoginSuccessful;

        public LoginViewModel(IAuthService authService, IUserSession userSession, INotificationManager notificationManager)
        {
            LoginCommand = new RelayCommand(ExecuteLogin, CanExecuteLogin);
            _authService = authService;
            _userSession = userSession;
            _notificationManager = notificationManager;
        }

        // Асинхронная отправка запроса авторизации на сервер с последующим разбором сессии пользователя
        private async void ExecuteLogin(object parameter)
        {
            var container = parameter as FrameworkElement;
            if (container == null) return;
            var passwordBox = container.FindName("tbPassword") as PasswordBox;
            var loginBox = container.FindName("tbLogin") as TextBox;
            if (passwordBox == null || loginBox == null) return;
            try
            {
                var token = await _authService.AuthAsync(new LoginRequestDTO
                {
                    Login = loginBox.Text.Trim(),
                    Password = passwordBox.Password.Trim()
                });
                var userReq = new RegisterRequestDTO
                {
                    Login = _userSession.Login,
                    Role = _userSession.Role,
                };
                LoginSuccessful?.Invoke(userReq);
            }
            catch
            {
                ResetForm(passwordBox, loginBox);
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Неверный логин или пароль. Повторите попытку!",
                    Type = NotificationType.Error
                },
                expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Предикат валидации полей формы (команда неактивна, пока логин и пароль пустые)
        private bool CanExecuteLogin(object parameter)
        {
            var container = parameter as FrameworkElement;
            if (container == null) return false;
            var password = container.FindName("tbPassword") as PasswordBox;
            var login = container.FindName("tbLogin") as TextBox;
            return login?.Text?.Length > 0 && password?.Password?.Length > 0;
        }

        // Полная очистка текстовых полей ввода формы авторизации при возникновении ошибки входа
        private void ResetForm(PasswordBox passwordBox, TextBox loginBox)
        {
            passwordBox.Clear();
            loginBox.Clear();
        }
    }
}