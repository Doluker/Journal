using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Users;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalWPF.ViewModels.Auth;
using JournalWPF.ViewModels.Components;
using Notifications.Wpf;
using System;
using System.Windows;
using System.Windows.Controls;

namespace JournalWPF.ViewModels.Handlers
{
    public class AuthEventsHandler : IEventHandler
    {
        private readonly LoginViewModel _loginVM;
        private readonly RegisterViewModel _registerVM;
        private readonly HeaderBarViewModel _headerVM;
        private readonly INavigationService _navService;
        private readonly IUserSession _userSession;
        private readonly IRegisterService _registerService;
        private readonly IAuthService _authService;
        private readonly SidebarViewModel _sidebarVM;
        private readonly ProfileViewModel _profileVM;
        private readonly INotificationManager _notificationManager;

        public AuthEventsHandler(
            LoginViewModel loginVM,
            RegisterViewModel registerVM,
            HeaderBarViewModel headerVM,
            INavigationService navService,
            IUserSession userSession,
            IRegisterService registerService,
            IAuthService authService,
            SidebarViewModel sidebarVM,
            ProfileViewModel profileVM,
            INotificationManager notificationManager)
        {
            _loginVM = loginVM;
            _registerVM = registerVM;
            _headerVM = headerVM;
            _navService = navService;
            _userSession = userSession;
            _registerService = registerService;
            _authService = authService;
            _sidebarVM = sidebarVM;
            _profileVM = profileVM;
            _notificationManager = notificationManager;
        }

        // Централизованная подписка на события авторизации, регистрации и переключения экранов
        public void Subscribe(MainViewModel mainVM)
        {
            _loginVM.LoginSuccessful += (userReq) => OnLoginSync(userReq);

            _registerVM.RegisterSuccessful += async (userReq) =>
            {
                try
                {
                    userReq.Role = "Student";
                    await _registerService.UserRegister(userReq, "Student");
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Регистрация прошла успешно!",
                        Type = NotificationType.Success
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    var token = await _authService.AuthAsync(new LoginRequestDTO
                    {
                        Login = userReq.Login.Trim(),
                        Password = userReq.Password.Trim()
                    });
                    _userSession.Token = token.AccessToken;
                    _userSession.RefreshToken = token.RefreshToken;
                    OnLoginSync(userReq);
                }
                catch
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = $"Не удалось завершить регистрацию пользователя!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            };

            _profileVM.ChangePasswordEvent += (oldPassword, newPassword) => _authService.ChangePasswordAsync(new ChangePasswordRequestDTO { Login = _userSession.Login, OldPassword = oldPassword, NewPassword = newPassword });

            _headerVM.SwapSuccessful += async () =>
            {
                if (_headerVM.btContent == "Регистрация")
                {
                    _headerVM.btContent = "Вход";
                    _navService.NavigateTo<RegisterViewModel>();
                    await _registerVM.LoadGroups();
                }
                else
                {
                    _headerVM.btContent = "Регистрация";
                    _navService.NavigateTo<LoginViewModel>();
                }
            };
        }

        // Инициализация глобального контекста сессии, подгрузка полноценного профиля и перевод пользователя в приложение
        private void OnLoginSync(RegisterRequestDTO userReq)
        {
            _userSession.Role = userReq.Role;
            _userSession.Login = userReq.Login;

            Application.Current.Dispatcher.InvokeAsync(async () =>
            {
                try
                {
                    _sidebarVM.Role = GetNameRole(_userSession.Role);

                    BaseProfileDTO fullProfile = await _authService.GetMyProfile();
                    fullProfile.Role = _userSession.Role;

                    _sidebarVM.GetProfileData(fullProfile);
                    _profileVM.GetProfile(fullProfile);
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = $"Успешный вход! Добро пожаловать {fullProfile.Name}!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    _navService.NavigateTo<ProfileViewModel>();
                }
                catch (Exception)
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка авторизации",
                        Message = "Не удалось загрузить данные профиля сессии!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            });
        }

        // Вспомогательный маппинг строкового кода роли в текстовое название для боковой панели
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