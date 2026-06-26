using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Admin
{
    public class TeacherSubjectsViewModel : ObservableObject
    {
        private readonly ICommonService _commonService;
        private readonly IAdminService _adminService;
        private readonly INotificationManager _notificationManager;

        private List<BaseProfileDTO> _allTeachers = new();
        private List<SubjectDTO> _allSubjects = new();

        public ObservableCollection<BaseProfileDTO> FilteredTeachers { get; set; } = new();
        public ObservableCollection<SubjectDTO> AssignedSubjects { get; set; } = new();
        public ObservableCollection<SubjectDTO> AvailableSubjects { get; set; } = new();

        private string _searchText;
        // Строка фильтрации для поиска преподавателя по ФИО в левой панели
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FilterTeachers();
                }
            }
        }

        private BaseProfileDTO _selectedTeacher;
        // Текущий выбранный преподаватель, для которого настраивается список предметов
        public BaseProfileDTO SelectedTeacher
        {
            get => _selectedTeacher;
            set
            {
                if (SetProperty(ref _selectedTeacher, value))
                {
                    OnPropertyChanged(nameof(ManagementPanelVisibility));
                    _ = LoadTeacherSubjectsAsync();
                }
            }
        }

        private int? _selectedSubjectId;
        // ID выбранной в ComboBox дисциплины для её последующего назначения
        public int? SelectedSubjectId
        {
            get => _selectedSubjectId;
            set => SetProperty(ref _selectedSubjectId, value);
        }

        // Управляет видимостью правой панели управления (скрыта, пока не выбран преподаватель)
        public Visibility ManagementPanelVisibility => SelectedTeacher != null ? Visibility.Visible : Visibility.Collapsed;

        public ICommand AssignSubjectCommand { get; }
        public ICommand RemoveSubjectCommand { get; }

        public TeacherSubjectsViewModel(ICommonService commonService, IAdminService adminService, INotificationManager notificationManager)
        {
            _commonService = commonService;
            _adminService = adminService;
            _notificationManager = notificationManager;

            AssignSubjectCommand = new RelayCommand(async _ => await AssignSubjectAsync(), _ => SelectedSubjectId.HasValue);
            RemoveSubjectCommand = new RelayCommand(async param => await RemoveSubjectAsync(param as SubjectDTO));
        }

        // Первоначальная асинхронная загрузка полного списка сотрудников и доступных в системе предметов
        public async Task InitializeDataAsync()
        {
            try
            {
                var teachers = await _commonService.GetTeachersAsync() ?? new List<TeacherProfileDTO>();
                var curators = await _commonService.GetCuratorsAsync() ?? new List<CuratorProfileDTO>();
                var allStaff = teachers.Cast<BaseProfileDTO>().Union(curators.Cast<BaseProfileDTO>()).ToList();
                _allTeachers = allStaff.OrderBy(t => t.FullName).ToList();

                _allSubjects = await _commonService.GetSubjectsAsync() ?? new List<SubjectDTO>();

                FilterTeachers();
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить списки преподавателей и дисциплин!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Фильтрация локального списка преподавателей на основе введенного текста в поле поиска
        private void FilterTeachers()
        {
            FilteredTeachers.Clear();
            var query = _allTeachers.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                query = query.Where(t => t.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            foreach (var teacher in query)
            {
                FilteredTeachers.Add(teacher);
            }
        }

        // Загрузка дисциплин выбранного сотрудника и распределение остальных предметов в список доступных
        private async Task LoadTeacherSubjectsAsync()
        {
            if (SelectedTeacher == null) return;

            try
            {
                AssignedSubjects.Clear();
                AvailableSubjects.Clear();
                SelectedSubjectId = null;

                var assigned = await _adminService.GetSubjectsByTeacherAsync(SelectedTeacher.Id) ?? new List<SubjectDTO>();

                foreach (var sub in assigned)
                {
                    AssignedSubjects.Add(sub);
                }

                var assignedIds = assigned.Select(a => a.Id).ToHashSet();
                var available = _allSubjects.Where(s => !assignedIds.Contains(s.Id)).OrderBy(s => s.Value);

                foreach (var sub in available)
                {
                    AvailableSubjects.Add(sub);
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить дисциплины выбранного преподавателя!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Асинхронный запрос к API для связывания выбранного предмета с текущим преподавателем
        private async Task AssignSubjectAsync()
        {
            if (SelectedTeacher == null || !SelectedSubjectId.HasValue) return;

            try
            {
                bool success = await _adminService.AssignSubjectToTeacherAsync(SelectedTeacher.Id, SelectedSubjectId.Value);
                if (success)
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Успешное привязки дисциплины!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    await LoadTeacherSubjectsAsync();
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось привязать дисциплину к преподавателю!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Подтверждение операции и отправка запроса на удаление связи между предметом и преподавателем
        private async Task RemoveSubjectAsync(SubjectDTO subject)
        {
            if (SelectedTeacher == null || subject == null) return;

            var confirm = MessageBox.Show($"Удалить привязку дисциплины '{subject.Value}' у преподавателя {SelectedTeacher.FullName}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                bool success = await _adminService.RemoveSubjectFromTeacherAsync(SelectedTeacher.Id, subject.Id);
                if (success)
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Успешное удаление привязки дисциплины!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    await LoadTeacherSubjectsAsync();
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось удалить привязку дисциплины!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }
    }
}