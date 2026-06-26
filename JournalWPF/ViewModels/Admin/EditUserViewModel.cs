using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Users;
using JournalWPF.Core;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Admin
{
    public class EditUserViewModel : ObservableObject
    {
        public event Action<RegisterRequestDTO> SaveEvent;
        public event Action<string> DeleteEvent;
        public event Action CancelEvent;

        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CancelCommand { get; }

        private string _title;
        // Заголовок окна (динамически меняется: создание/редактирование)
        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        private bool _loginOnlyRead;
        // Флаг блокировки логина (true при редактировании существующего пользователя)
        public bool LoginOnlyRead
        {
            get => _loginOnlyRead;
            set
            {
                if (SetProperty(ref _loginOnlyRead, value))
                {
                    OnPropertyChanged(nameof(IsRoleEnabled));
                    DeleteButtonVisibility = value ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        // Управляет доступностью смены роли (запрещено менять роль существующим студентам)
        public bool IsRoleEnabled => !LoginOnlyRead || User?.Role != "Student";

        private double _loginOpacity;
        // Прозрачность поля ввода логина для визуального отображения режима ReadOnly
        public double LoginOpacity
        {
            get => _loginOpacity;
            set => SetProperty(ref _loginOpacity, value);
        }

        private Visibility _deleteButtonVisibility = Visibility.Collapsed;
        // Управление видимостью кнопки удаления пользователя
        public Visibility DeleteButtonVisibility
        {
            get => _deleteButtonVisibility;
            set => SetProperty(ref _deleteButtonVisibility, value);
        }

        private List<string> _roles = new();
        public List<string> Roles
        {
            get => _roles;
            set => SetProperty(ref _roles, value);
        }

        private List<GroupDTO> _groups = new();
        public List<GroupDTO> Groups
        {
            get => _groups;
            set => SetProperty(ref _groups, value);
        }

        private RegisterRequestDTO _startUser;
        private RegisterRequestDTO _user;
        public RegisterRequestDTO User
        {
            get => _user;
            set => SetProperty(ref _user, value);
        }

        // Обертка для привязки роли пользователя к ComboBox с триггером изменения полей
        public string SelectedRole
        {
            get => User?.Role;
            set
            {
                if (User != null && User.Role != value)
                {
                    User.Role = value;
                    OnPropertyChanged(nameof(SelectedRole));
                    HandleRoleChange(value);
                }
            }
        }

        // Конвертер DateOnly из DTO в DateTime? для системного DatePicker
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

        public EditUserViewModel()
        {
            SaveCommand = new RelayCommand(_ => SaveEvent?.Invoke(User), CanExecuteSave);
            DeleteCommand = new RelayCommand(_ => DeleteConfirm(), _ => LoginOnlyRead);
            CancelCommand = new RelayCommand(_ => CancelEvent?.Invoke());
        }
        // Окно подтверждения удаления пользователя по его уникальному логину
        private void DeleteConfirm()
        {
            if (User == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите безвозвратно удалить пользователя с логином \"{User.Login}\"?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                DeleteEvent?.Invoke(User.Login);
            }
        }

        // Сброс и предзаполнение специфичных для ролей полей (оклады, группы, ID должностей)
        private void HandleRoleChange(string role)
        {
            if (User == null) return;

            switch (role)
            {
                case "Student":
                    User.Salary = null;
                    User.PostId = null;
                    break;
                case "Teacher":
                    User.GroupId = null;
                    User.PostId = 2;
                    break;
                case "Curator":
                    User.GroupId = null;
                    User.PostId = 3;
                    break;
                case "Admin":
                    User.GroupId = null;
                    User.Salary = null;
                    User.PostId = 1;
                    break;
            }

            CommandManager.InvalidateRequerySuggested();
        }

        // Валидация заполнения обязательных полей и проверка наличия изменений исходных данных
        private bool CanExecuteSave(object parameter)
        {
            if (User == null) return false;

            bool hasRequiredFields = !string.IsNullOrWhiteSpace(User.Surname) &&
                                     !string.IsNullOrWhiteSpace(User.Name) &&
                                     !string.IsNullOrWhiteSpace(User.Login) &&
                                     !string.IsNullOrWhiteSpace(User.Role);

            if (!hasRequiredFields) return false;

            if (User.Role == "Student" && User.GroupId == null) return false;

            if (_startUser == null) return true;

            return User.Surname != _startUser.Surname ||
                   User.Name != _startUser.Name ||
                   User.Patronymic != _startUser.Patronymic ||
                   User.Salary != _startUser.Salary ||
                   User.GroupId != _startUser.GroupId ||
                   User.Login != _startUser.Login ||
                   User.Phone != _startUser.Phone ||
                   User.Birthday != _startUser.Birthday ||
                   User.Role != _startUser.Role;
        }

        // Настройка списков доступных ролей и копирование объекта для отслеживания изменений формы
        public void SetupFormMode()
        {
            OnPropertyChanged(nameof(SelectedBirthday));
            OnPropertyChanged(nameof(SelectedRole));
            OnPropertyChanged(nameof(IsRoleEnabled));

            if (!LoginOnlyRead)
            {
                Roles = new List<string> { "Admin", "Teacher", "Curator", "Student" };
                DeleteButtonVisibility = Visibility.Collapsed;
                _startUser = null;
            }
            else
            {
                Roles = User?.Role == "Student"
                    ? new List<string> { "Student" }
                    : new List<string> { "Admin", "Teacher", "Curator" };

                DeleteButtonVisibility = Visibility.Visible;

                _startUser = new RegisterRequestDTO()
                {
                    Surname = User.Surname,
                    Name = User.Name,
                    Patronymic = User.Patronymic,
                    Salary = User.Salary,
                    GroupId = User.GroupId,
                    Login = User.Login,
                    Phone = User.Phone,
                    Birthday = User.Birthday,
                    Role = User.Role,
                    PostId = User.PostId
                };
            }
        }
    }
}