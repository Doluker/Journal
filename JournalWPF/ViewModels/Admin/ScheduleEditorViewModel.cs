using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Users;
using JournalDTO.DTOs.Lessons;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using JournalWPF.Models;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Admin
{
    public class ScheduleEditorViewModel : ObservableObject
    {
        private readonly ICommonService _commonService;
        private readonly IAdminService _adminService;
        private readonly INotificationManager _notificationManager;

        private int? _lessonId;
        private string _tempSubjectName;
        private ScheduleRowModel _targetRowModel;
        private bool _isTemplateMode;

        public event Action SuccessEvent;
        public event Action CancelEvent;

        // Динамический заголовок окна в зависимости от режима (шаблон/добавление/редактирование)
        public string PageTitle => _isTemplateMode
            ? "Настройка пары в шаблоне"
            : (_lessonId.HasValue ? "Редактирование занятия" : "Добавление занятия");

        // Текст на главной кнопке действия
        public string SaveButtonText => _isTemplateMode
            ? "Сохранить в шаблон"
            : (_lessonId.HasValue ? "Сохранить изменения" : "Создать пару");

        public ObservableCollection<GroupDTO> Groups { get; set; } = new();
        public ObservableCollection<SubjectDTO> Subjects { get; set; } = new();
        public ObservableCollection<BaseProfileDTO> Teachers { get; set; } = new();

        public List<string> PairNumbers { get; } = new()
        {
            "1 пара (08:30 - 10:10)",
            "2 пара (10:20 - 12:00)",
            "3 пара (12:30 - 14:10)",
            "4 пара (14:20 - 16:00)",
            "5 пара (16:20 - 18:00)",
            "6 пара (18:10 - 19:40)"
        };

        public List<string> LessonTypes { get; } = new() { "Лекция", "Практика", "Лабораторная", "Экзамен/Зачет" };

        private DateTime? _lessonDate = DateTime.Today;
        public DateTime? LessonDate
        {
            get => _lessonDate;
            set => SetProperty(ref _lessonDate, value);
        }

        private string _selectedPairNumber;
        public string SelectedPairNumber
        {
            get => _selectedPairNumber;
            set => SetProperty(ref _selectedPairNumber, value);
        }

        private int? _selectedGroupId;
        public int? SelectedGroupId
        {
            get => _selectedGroupId;
            set => SetProperty(ref _selectedGroupId, value);
        }

        private int? _selectedSubjectId;
        public int? SelectedSubjectId
        {
            get => _selectedSubjectId;
            set => SetProperty(ref _selectedSubjectId, value);
        }

        private int? _selectedTeacherId;
        public int? SelectedTeacherId
        {
            get => _selectedTeacherId;
            set => SetProperty(ref _selectedTeacherId, value);
        }

        private string _selectedLessonType;
        public string SelectedLessonType
        {
            get => _selectedLessonType;
            set => SetProperty(ref _selectedLessonType, value);
        }

        private string _topic;
        public string Topic
        {
            get => _topic;
            set => SetProperty(ref _topic, value);
        }

        private Visibility _deleteButtonVisibility = Visibility.Collapsed;
        public Visibility DeleteButtonVisibility
        {
            get => _deleteButtonVisibility;
            set => SetProperty(ref _deleteButtonVisibility, value);
        }

        public ICommand SaveLessonCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CancelCommand { get; }

        public ScheduleEditorViewModel(ICommonService commonService, IAdminService adminService, INotificationManager notificationManager)
        {
            _commonService = commonService;
            _adminService = adminService;
            _notificationManager = notificationManager;

            SaveLessonCommand = new RelayCommand(async _ => await SaveLessonAsync(), CanSave);
            DeleteCommand = new RelayCommand(async _ => await DeleteLessonAsync());
            CancelCommand = new RelayCommand(_ => CancelEvent?.Invoke());
        }

        // Первоначальный маппинг данных и переключение режимов окна (обычный урок или строка шаблона)
        public void SetupForm(int? lessonId, int? defaultGroupId, DateTime? defaultDate, int? defaultPairNumber, object rowModel = null)
        {
            _lessonId = lessonId;
            LessonDate = defaultDate ?? DateTime.Today;
            SelectedGroupId = defaultGroupId;
            _tempSubjectName = null;

            _targetRowModel = rowModel as ScheduleRowModel;
            _isTemplateMode = _targetRowModel != null && (!_lessonId.HasValue || _lessonId.Value == 0);

            if (defaultPairNumber.HasValue && defaultPairNumber.Value >= 1 && defaultPairNumber.Value <= PairNumbers.Count)
            {
                SelectedPairNumber = PairNumbers[defaultPairNumber.Value - 1];
            }

            if (_targetRowModel != null)
            {
                _tempSubjectName = _targetRowModel.SubjectName;
                SelectedTeacherId = _targetRowModel.TeacherId;
                SelectedLessonType = _targetRowModel.LessonType == "—" ? null : _targetRowModel.LessonType;
                Topic = _targetRowModel.Topic;

                if (_targetRowModel.SubjectId.HasValue)
                {
                    SelectedSubjectId = _targetRowModel.SubjectId;
                }
            }
            else
            {
                SelectedSubjectId = null;
                SelectedTeacherId = null;
                SelectedLessonType = null;
                Topic = string.Empty;
            }
            bool canDelete = (_lessonId.HasValue && _lessonId.Value != 0) || (_isTemplateMode && _targetRowModel?.SubjectId != null);
            DeleteButtonVisibility = canDelete ? Visibility.Visible : Visibility.Collapsed;

            OnPropertyChanged(nameof(PageTitle));
            OnPropertyChanged(nameof(SaveButtonText));
        }

        // Асинхронная загрузка справочников групп, предметов и объединение преподавателей с кураторами в общий список
        public async Task LoadDirectoriesAsync()
        {
            try
            {
                int? savedGroupId = SelectedGroupId;
                int? savedTeacherId = SelectedTeacherId;
                int? savedSubjectId = SelectedSubjectId;

                Groups.Clear();
                Subjects.Clear();
                Teachers.Clear();

                var loadedGroups = await _commonService.GetGroupsAsync() ?? new List<GroupDTO>();
                foreach (var g in loadedGroups) Groups.Add(g);

                var loadedSubjects = await _commonService.GetSubjectsAsync() ?? new List<SubjectDTO>();
                foreach (var s in loadedSubjects) Subjects.Add(s);

                var teachers = await _commonService.GetTeachersAsync() ?? new List<TeacherProfileDTO>();
                var curators = await _commonService.GetCuratorsAsync() ?? new List<CuratorProfileDTO>();
                var allStaff = teachers.Cast<BaseProfileDTO>().Union(curators.Cast<BaseProfileDTO>()).ToList();
                foreach (var t in allStaff) Teachers.Add(t);
                if (savedGroupId.HasValue && Groups.Any(g => g.Id == savedGroupId))
                    SelectedGroupId = savedGroupId;

                if (savedTeacherId.HasValue && Teachers.Any(g => g.Id == savedTeacherId))
                    SelectedTeacherId = savedTeacherId;

                if (savedSubjectId.HasValue && Subjects.Any(s => s.Id == savedSubjectId))
                {
                    SelectedSubjectId = savedSubjectId;
                }
                else if (!string.IsNullOrEmpty(_tempSubjectName))
                {
                    var match = Subjects.FirstOrDefault(s => s.Value == _tempSubjectName);
                    if (match != null) SelectedSubjectId = match.Id;
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить справочники для редактора занятий!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Предикат доступности сохранения (кнопка заблокирована, пока не выбраны все ключевые поля)
        private bool CanSave(object parameter)
        {
            return LessonDate.HasValue &&
                   !string.IsNullOrEmpty(SelectedPairNumber) &&
                   SelectedGroupId.HasValue &&
                   SelectedSubjectId.HasValue &&
                   SelectedTeacherId.HasValue &&
                   !string.IsNullOrEmpty(SelectedLessonType);
        }

        // Асинхронное создание или обновление занятия в бэкенде, либо локальное сохранение в строку-шаблон
        private async Task SaveLessonAsync()
        {
            try
            {
                if (!SelectedGroupId.HasValue || !SelectedSubjectId.HasValue || !SelectedTeacherId.HasValue) return;

                int pairNumberInt = int.Parse(SelectedPairNumber.Substring(0, 1));
                DateTime finalDateTime = LessonDate.Value.Date;
                try
                {
                    var timeStartStr = SelectedPairNumber.Split('(', '-')[1].Trim();
                    var timeParts = timeStartStr.Split(':');
                    int hours = int.Parse(timeParts[0]);
                    int minutes = int.Parse(timeParts[1]);
                    finalDateTime = finalDateTime.AddHours(hours).AddMinutes(minutes);
                }
                catch
                {
                    finalDateTime = LessonDate.Value.Date;
                }

                if (_isTemplateMode)
                {
                    var currentSubject = Subjects.FirstOrDefault(s => s.Id == SelectedSubjectId.Value);
                    var currentTeacher = Teachers.FirstOrDefault(t => t.Id == SelectedTeacherId.Value);

                    _targetRowModel.SubjectId = SelectedSubjectId.Value;
                    _targetRowModel.SubjectName = currentSubject?.Value ?? "—";
                    _targetRowModel.TeacherId = SelectedTeacherId.Value;
                    _targetRowModel.TeacherName = currentTeacher?.FullName ?? "—";
                    _targetRowModel.LessonType = SelectedLessonType;
                    _targetRowModel.Topic = string.IsNullOrWhiteSpace(Topic) ? null : Topic;

                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Пара успешно сохранена в шаблон автозаполнения!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    SuccessEvent?.Invoke();
                    return;
                }
                int lessonTypeId = SelectedLessonType switch
                {
                    "Лекция" => 1,
                    "Практика" => 2,
                    "Лабораторная" => 3,
                    "Экзамен/Зачет" => 4,
                    _ => 1
                };

                bool success;
                if (!_lessonId.HasValue || _lessonId.Value == 0)
                {
                    var createDto = new CreateLessonDTO
                    {
                        SubjectId = SelectedSubjectId.Value,
                        TeacherId = SelectedTeacherId.Value,
                        Date = finalDateTime,
                        GroupId = SelectedGroupId.Value,
                        Number = pairNumberInt,
                        LessonTypeId = lessonTypeId,
                        Topic = string.IsNullOrWhiteSpace(Topic) ? null : Topic
                    };
                    success = await _adminService.SaveLessonAsync(createDto, 0);
                }
                else
                {
                    var updateDto = new UpdateLessonDTO
                    {
                        SubjectId = SelectedSubjectId.Value,
                        TeacherId = SelectedTeacherId.Value,
                        Date = finalDateTime,
                        GroupId = SelectedGroupId.Value,
                        Number = pairNumberInt,
                        LessonTypeId = lessonTypeId,
                        Topic = string.IsNullOrWhiteSpace(Topic) ? null : Topic
                    };
                    success = await _adminService.SaveLessonAsync(updateDto, _lessonId.Value);
                }

                if (success)
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Занятие успешно сохранено!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    SuccessEvent?.Invoke();
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось сохранить изменения занятия на сервере!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Удаление занятия из бэкенда через API (или полная очистка ячейки-шаблона)
        private async Task DeleteLessonAsync()
        {
            try
            {
                var confirm = MessageBox.Show("Вы уверены, что хотите удалить/очистить это занятие?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm != MessageBoxResult.Yes) return;

                if (_isTemplateMode && _targetRowModel != null)
                {
                    _targetRowModel.SubjectId = null;
                    _targetRowModel.SubjectName = "—";
                    _targetRowModel.TeacherId = null;
                    _targetRowModel.TeacherName = "—";
                    _targetRowModel.LessonType = "—";
                    _targetRowModel.Topic = null;
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Успех",
                        Message = "Пара успешно удалена из шаблона генератора!",
                        Type = NotificationType.Information
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    SuccessEvent?.Invoke();
                    return;
                }

                if (_lessonId.HasValue && _lessonId.Value != 0)
                {
                    bool success = await _adminService.DeleteLessonAsync(_lessonId.Value);
                    if (success)
                    {
                        _notificationManager.Show(new NotificationContent
                        {
                            Title = "Успех",
                            Message = "Занятие успешно удалено из базы данных!",
                            Type = NotificationType.Information
                        }, expirationTime: TimeSpan.FromSeconds(5));
                        SuccessEvent?.Invoke();
                    }
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Произошла ошибка при попытке удаления занятия!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }
    }
}