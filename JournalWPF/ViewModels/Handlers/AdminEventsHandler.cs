using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Users;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalWPF.ViewModels.Admin;
using Notifications.Wpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Handlers
{
    public class AdminEventsHandler : IEventHandler
    {
        private readonly UsersViewModel _usersVM;
        private readonly EditUserViewModel _editUserVM;
        private readonly GroupDirectoryViewModel _groupDirVM;
        private readonly SubjectDirectoryViewModel _subjectDirVM;
        private readonly EditSubjectViewModel _editSubjectVM;
        private readonly EditGroupViewModel _editGroupVM;
        private readonly ScheduleManagementViewModel _scheduleMgmtVM;
        private readonly ScheduleEditorViewModel _scheduleEditorVM;
        private readonly ScheduleGeneratorViewModel _scheduleGeneratorVM;
        private readonly SpecialityDirectoryViewModel _specialityDirVM;
        private readonly EditSpecialityViewModel _editSpecialityVM;
        private readonly IAdminService _adminService;
        private readonly ICommonService _commonService;
        private readonly INavigationService _navService;
        private readonly INotificationManager _notificationManager;
        private string _editorReturnTarget;

        public AdminEventsHandler(
            UsersViewModel usersVM,
            EditUserViewModel editUserVM,
            GroupDirectoryViewModel groupDirVM,
            EditGroupViewModel editGroupVM,
            IAdminService adminService,
            INavigationService navService,
            ICommonService commonService,
            SubjectDirectoryViewModel subjectDirVM,
            EditSubjectViewModel editSubjectVM,
            ScheduleManagementViewModel scheduleMgmtVM,
            ScheduleEditorViewModel scheduleEditorVM,
            ScheduleGeneratorViewModel scheduleGeneratorVM,
            SpecialityDirectoryViewModel specialityDirVM,
        EditSpecialityViewModel editSpecialityVM,
        INotificationManager notificationManager)
        {
            _usersVM = usersVM;
            _editUserVM = editUserVM;
            _groupDirVM = groupDirVM;
            _editGroupVM = editGroupVM;
            _adminService = adminService;
            _navService = navService;
            _commonService = commonService;
            _editSubjectVM = editSubjectVM;
            _subjectDirVM = subjectDirVM;
            _scheduleMgmtVM = scheduleMgmtVM;
            _scheduleEditorVM = scheduleEditorVM;
            _scheduleGeneratorVM = scheduleGeneratorVM;
            _specialityDirVM = specialityDirVM;
            _editSpecialityVM = editSpecialityVM;
            _notificationManager = notificationManager;
        }

        // Централизованная подписка на события взаимодействия между админскими компонентами и навигацией
        public void Subscribe(MainViewModel mainVM)
        {
            // --- Управление пользователями ---
            _usersVM.AddUserEvent += async () =>
            {
                _editUserVM.Title = "Создание учетной записи";
                _editUserVM.LoginOnlyRead = false;
                _editUserVM.LoginOpacity = 1;
                _editUserVM.User = new RegisterRequestDTO { Login = "", Name = "", Surname = "" };
                _editUserVM.Groups = await _adminService.GetGroupsAsync() ?? new();
                _editUserVM.SetupFormMode();
                _navService.NavigateTo<EditUserViewModel>();
            };

            _usersVM.EditUserEvent += async (user) => {
                    _editUserVM.Title = "Изменение учетной записи";
                    _editUserVM.LoginOnlyRead = true;
                    _editUserVM.LoginOpacity = 0.5;
                    _editUserVM.User = new RegisterRequestDTO
                    {
                        Name = user.Name,
                        Surname = user.Surname,
                        Patronymic = user.Patronymic,
                        Login = user.Login,
                        Birthday = user.Birthday,
                        Phone = user.Phone,
                        Role = user.Role,
                    };
                    _editUserVM.Groups = await _adminService.GetGroupsAsync() ?? new();
                    _editUserVM.SetupFormMode();
                    _navService.NavigateTo<EditUserViewModel>();
            };

            _editUserVM.SaveEvent += async (user) => {
                bool isNewUser = !_editUserVM.LoginOnlyRead;
                try
                {   
                    await _adminService.SaveUserAsync(user, isNewUser);
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = isNewUser ? "Успешное создание пользователя!" : "Успешное изменение пользователя!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    await _usersVM.LoadUsersAsync();
                    _navService.NavigateTo<UsersViewModel>();
                }
                catch (Exception)
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = isNewUser ? "Не удалось сохранить пользователя!" : "Не удалось сохранить изменения пользователя!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            };

            _editUserVM.DeleteEvent += async (login) =>
            {
                try
                {
                    await _adminService.DeleteUserAsync(login);
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Успешное удаление пользователя!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    await _usersVM.LoadUsersAsync();
                    _navService.NavigateTo<UsersViewModel>();
                }
                catch
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Не удалось удалить пользователя!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            };

            _editUserVM.CancelEvent += () => _navService.NavigateTo<UsersViewModel>();

            // --- Справочник учебных групп ---
            _groupDirVM.AddGroupEvent += async () => {
                _editGroupVM.Initialize(null);
                _editGroupVM.GetStartGroup();
                await _editGroupVM.LoadDataAsync();
                _navService.NavigateTo<EditGroupViewModel>();
            };

            _groupDirVM.EditGroupEvent += async (group) => {
                _editGroupVM.Initialize(group);
                _editGroupVM.GetStartGroup();
                await _editGroupVM.LoadDataAsync();
                _navService.NavigateTo<EditGroupViewModel>();
            };

            _editGroupVM.SaveEvent += async (group) => {
                try
                {
                    await _adminService.SaveGroupAsync(group);
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Успешное сохранение группы!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    await _groupDirVM.LoadGroupsAsync();
                    _navService.NavigateTo<GroupDirectoryViewModel>();
                }
                catch (Exception)
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Не удалось сохранить изменения учебной группы!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            };

            _editGroupVM.DeleteEvent += async (id) =>
            {
                try
                {
                    await _adminService.DeleteGroupAsync(id);
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Успешное удаление группы!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    await _groupDirVM.LoadGroupsAsync();
                    _navService.NavigateTo<GroupDirectoryViewModel>();
                }
                catch
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Не удалось удалить группу!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            };

            _editGroupVM.CancelEvent += () => _navService.NavigateTo<GroupDirectoryViewModel>();

            // --- Справочник дисциплин ---
            _subjectDirVM.AddSubjectEvent += () =>
            {
                _editSubjectVM.Initialize(null);
                _navService.NavigateTo<EditSubjectViewModel>();
            };

            _subjectDirVM.EditSubjectEvent += (selectedSubject) =>
            {
                _editSubjectVM.Initialize(selectedSubject);
                _navService.NavigateTo<EditSubjectViewModel>();
            };

            _editSubjectVM.SaveSuccess += async (id, value, description) =>
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Предупреждение",
                        Message = "Наименование дисциплины не может быть пустым!",
                        Type = NotificationType.Warning
                    },
                    expirationTime: TimeSpan.FromSeconds(5));
                    return;
                }

                try
                {
                    var dto = new SubjectDTO
                    {
                        Id = id,
                        Value = value.Trim(),
                        Description = description?.Trim()
                    };

                    await _adminService.SaveSubjectAsync(dto);
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Дисциплина успешно сохранена!",
                        Type = NotificationType.Information
                    },
                    expirationTime: TimeSpan.FromSeconds(5));
                    await _subjectDirVM.LoadSubjectsAsync();
                    _navService.NavigateTo<SubjectDirectoryViewModel>();
                }
                catch
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Не удалось сохранить изменения дисциплины!",
                        Type = NotificationType.Error
                    },
                    expirationTime: TimeSpan.FromSeconds(5));
                }
            };
            _editSubjectVM.DeleteSuccess += async (id) =>
            {
                try
                {
                    await _adminService.DeleteSubjectAsync(id);
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Дисциплина успешно удалена!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    await _subjectDirVM.LoadSubjectsAsync();
                    _navService.NavigateTo<SubjectDirectoryViewModel>();
                }
                catch
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Не удалось удалить дисциплину из системы!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            };
            _editSubjectVM.CancelEvent += () => _navService.NavigateTo<SubjectDirectoryViewModel>();
            // --- Справочник специальностей ---
            _specialityDirVM.AddSpecialityEvent += () =>
            {
                _editSpecialityVM.Initialize(null);
                _navService.NavigateTo<EditSpecialityViewModel>();
            };

            _specialityDirVM.EditSpecialityEvent += (selectedSpec) =>
            {
                _editSpecialityVM.Initialize(selectedSpec);
                _navService.NavigateTo<EditSpecialityViewModel>();
            };

            _editSpecialityVM.SaveSuccess += async (id, value, description) =>
            {
                if (string.IsNullOrWhiteSpace(value) || string.IsNullOrWhiteSpace(description))
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Предупреждение",
                        Message = "Код и наименование специальности обязательны для заполнения!",
                        Type = NotificationType.Warning
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    return;
                }

                try
                {
                    var dto = new SpecialityDTO
                    {
                        Id = id,
                        Value = value.Trim(),
                        Description = description.Trim()
                    };

                    await _adminService.SaveSpecialityAsync(dto);
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Специальность успешно сохранена!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));

                    await _specialityDirVM.LoadSpecialitiesAsync();
                    _navService.NavigateTo<SpecialityDirectoryViewModel>();
                }
                catch
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Не удалось сохранить изменения специальности!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            };

            _editSpecialityVM.DeleteSuccess += async (id) =>
            {
                try
                {
                    await _adminService.DeleteSpecialityAsync(id);
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Специальность успешно удалена!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));

                    await _specialityDirVM.LoadSpecialitiesAsync();
                    _navService.NavigateTo<SpecialityDirectoryViewModel>();
                }
                catch
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Не удалось удалить специальность! Проверьте, нет ли привязанных групп.",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            };

            _editSpecialityVM.CancelEvent += () => _navService.NavigateTo<SpecialityDirectoryViewModel>();

            // --- Управление и генерация расписания ---
            _scheduleMgmtVM.OpenEditorEvent += async (lessonId, groupId, groupCode, date, pairNumber, rowModel) =>
            {
                _editorReturnTarget = "Management";
                _scheduleEditorVM.SetupForm(lessonId, groupId, date, pairNumber, rowModel);
                await _scheduleEditorVM.LoadDirectoriesAsync();
                _navService.NavigateTo<ScheduleEditorViewModel>();
            };

            _scheduleMgmtVM.OpenSchuduleGeneratorEvent += () =>
            {
                _navService.NavigateTo<ScheduleGeneratorViewModel>();
                _ = _scheduleGeneratorVM.LoadInitialDataAsync();
            };

            _scheduleGeneratorVM.OpenEditorEvent += async (lessonId, groupId, groupCode, date, pairNumber, rowModel) =>
            {
                _editorReturnTarget = "Generator";
                _scheduleEditorVM.SetupForm(lessonId, groupId, date, pairNumber, rowModel);
                await _scheduleEditorVM.LoadDirectoriesAsync();
                _navService.NavigateTo<ScheduleEditorViewModel>();
            };

            _scheduleEditorVM.SuccessEvent += async () =>
            {
                if (_editorReturnTarget == "Generator")
                {
                    _navService.NavigateTo<ScheduleGeneratorViewModel>();
                }
                else
                {
                    await _scheduleMgmtVM.RefreshScheduleAsync();
                    _navService.NavigateTo<ScheduleManagementViewModel>();
                }
            };

            _scheduleEditorVM.CancelEvent += () =>
            {
                if (_editorReturnTarget == "Generator")
                {
                    _navService.NavigateTo<ScheduleGeneratorViewModel>();
                }
                else
                {
                    _navService.NavigateTo<ScheduleManagementViewModel>();
                }
            };
        }
    }
}
