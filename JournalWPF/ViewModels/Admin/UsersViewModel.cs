using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Input;
using JournalDTO.DTOs.Users;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Admin
{
    public class UsersViewModel : ObservableObject
    {
        private readonly IAdminService _adminService;
        private readonly ICommonService _commonService;
        private readonly INotificationManager _notificationManager;

        public ICommand AddUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public event Action AddUserEvent;
        public event Action<BaseProfileDTO> EditUserEvent;

        private List<BaseProfileDTO> _students = new();
        private List<BaseProfileDTO> _employees = new();
        private List<BaseProfileDTO> _displayedUsers;

        // Текущий список пользователей (студенты или сотрудники), отображаемый в DataGrid
        public List<BaseProfileDTO> DisplayedUsers
        {
            get => _displayedUsers;
            set => SetProperty(ref _displayedUsers, value);
        }

        private int _selectedTypeIndex = 0;
        // Индекс выбранной вкладки/типа пользователей (0 — студенты, 1 — сотрудники) для фильтрации
        public int SelectedTypeIndex
        {
            get => _selectedTypeIndex;
            set
            {
                if (SetProperty(ref _selectedTypeIndex, value))
                {
                    UpdateDisplayedUsers();
                }
            }
        }

        private BaseProfileDTO _selectedUser;
        // Выбранный пользователь в списке для последующего редактирования
        public BaseProfileDTO SelectedUser
        {
            get => _selectedUser;
            set => SetProperty(ref _selectedUser, value);
        }

        public UsersViewModel(IAdminService adminService, ICommonService commonService, INotificationManager notificationManager)
        {
            _adminService = adminService;
            _commonService = commonService;
            _notificationManager = notificationManager;

            EditUserCommand = new RelayCommand(_ =>
            {
                if (SelectedUser != null)
                {
                    EditUserEvent?.Invoke(SelectedUser);
                }
            });
            AddUserCommand = new RelayCommand(_ => AddUserEvent?.Invoke());
        }

        // Асинхронная параллельная загрузка списков студентов и сотрудников с сервера
        public async Task LoadUsersAsync()
        {
            try
            {
                _students = await _commonService.GetStudentsAsync() ?? new();
                _employees = await _commonService.GetEmployeesAsync() ?? new();
                UpdateDisplayedUsers();
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить список пользователей!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Переключение отображаемой коллекции в зависимости от выбранного индекса вкладки
        private void UpdateDisplayedUsers()
        {
            if (SelectedTypeIndex == 0)
            {
                DisplayedUsers = _students;
            }
            else
            {
                DisplayedUsers = _employees;
            }
        }
    }
}