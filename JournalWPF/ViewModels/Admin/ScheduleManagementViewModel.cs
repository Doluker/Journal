using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Lessons;
using JournalWPF.Models;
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
    public class ScheduleManagementViewModel : ObservableObject
    {
        private readonly ICommonService _commonService;
        private readonly IAdminService _adminService;
        private readonly INotificationManager _notificationManager;

        public event Action<int?, int, string, DateTime, int, ScheduleRowModel> OpenEditorEvent;
        public event Action OpenSchuduleGeneratorEvent;

        public ObservableCollection<GroupDTO> Groups { get; } = new();

        private int? _selectedGroupId;
        public int? SelectedGroupId
        {
            get => _selectedGroupId;
            set { if (SetProperty(ref _selectedGroupId, value)) _ = RefreshScheduleAsync(); }
        }

        private DateTime? _selectedDate = DateTime.Today;
        public DateTime? SelectedDate
        {
            get => _selectedDate;
            set { if (SetProperty(ref _selectedDate, value)) _ = RefreshScheduleAsync(); }
        }

        public ObservableCollection<ScheduleRowModel> DaySchedule { get; set; } = new();

        private ScheduleRowModel _selectedRow;
        public ScheduleRowModel SelectedRow
        {
            get => _selectedRow;
            set => SetProperty(ref _selectedRow, value);
        }
        public ICommand OpenGeneratorCommand { get; }
        public ICommand AddLessonCommand { get; }
        public ICommand EditLessonCommand { get; }

        public ScheduleManagementViewModel(ICommonService commonService, IAdminService adminService, INotificationManager notificationManager)
        {
            _commonService = commonService;
            _adminService = adminService;
            _notificationManager = notificationManager;

            OpenGeneratorCommand = new RelayCommand(_ => OpenSchuduleGeneratorEvent?.Invoke());
            AddLessonCommand = new RelayCommand(
                _ => OpenEditForm(SelectedRow, isNew: true),
                _ => SelectedGroupId.HasValue && SelectedDate.HasValue
            );
            EditLessonCommand = new RelayCommand(
                _ => {
                    if (SelectedRow == null) return;
                    bool isNew = !SelectedRow.LessonId.HasValue;
                    OpenEditForm(SelectedRow, isNew);
                },
                _ => SelectedRow != null
            );
            InitializeEmptyGrid();
        }

        // Заполнение таблицы расписания на день дефолтными пустыми строками ("окнами") от 1 до 6 пары
        private void InitializeEmptyGrid()
        {
            DaySchedule.Clear();
            for (int i = 1; i <= 6; i++)
            {
                DaySchedule.Add(new ScheduleRowModel
                {
                    PairNumber = i,
                    SubjectName = "— Окно (Занятие не назначено) —",
                    TeacherName = "—",
                    LessonType = "—"
                });
            }
        }

        // Асинхронная загрузка списка групп для ComboBox при первом открытии вкладки
        public async Task LoadInitialDataAsync()
        {
            try
            {
                if (Groups.Any())
                {
                    await RefreshScheduleAsync();
                    return;
                }
                Groups.Clear();
                var loadedGroups = await _commonService.GetGroupsAsync() ?? new List<GroupDTO>();
                foreach (var g in loadedGroups)
                {
                    Groups.Add(g);
                }
                InitializeEmptyGrid();
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить список групп!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Загрузка реальных занятий с сервера для выбранной группы на определенную дату и маппинг их в сетку пар
        public async Task RefreshScheduleAsync()
        {
            if (!SelectedGroupId.HasValue || !SelectedDate.HasValue)
            {
                InitializeEmptyGrid();
                return;
            }

            try
            {
                var lessons = await _adminService.GetLessonsByGroupAndDateAsync(SelectedGroupId.Value, SelectedDate.Value) ?? new List<LessonDTO>();

                var localGrid = new List<ScheduleRowModel>();

                for (int i = 1; i <= 6; i++)
                {
                    var lesson = lessons.FirstOrDefault(l => l.Number == i);
                    if (lesson != null)
                    {
                        localGrid.Add(new ScheduleRowModel
                        {
                            PairNumber = i,
                            LessonId = lesson.Id,
                            SubjectName = lesson.Subject,
                            TeacherId = lesson.TeacherId,
                            TeacherName = lesson.Teacher,
                            LessonType = lesson.LessonType,
                            Topic = lesson.Topic
                        });
                    }
                    else
                    {
                        localGrid.Add(new ScheduleRowModel
                        {
                            PairNumber = i,
                            SubjectName = "— Окно (Занятие не назначено) —",
                            TeacherName = "—",
                            LessonType = "—"
                        });
                    }
                }

                DaySchedule.Clear();
                foreach (var row in localGrid)
                {
                    DaySchedule.Add(row);
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось обновить расписание!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Подготовка параметров и запуск события для открытия окна создания/редактирования пары
        private void OpenEditForm(ScheduleRowModel row, bool isNew)
        {
            var currentGroup = Groups.FirstOrDefault(g => g.Id == SelectedGroupId);
            if (currentGroup == null || !SelectedDate.HasValue) return;

            int pairNumber = row?.PairNumber ?? 1;
            int? lessonId = isNew ? null : row?.LessonId;

            OpenEditorEvent?.Invoke(lessonId, SelectedGroupId.Value, currentGroup.Code, SelectedDate.Value, pairNumber, isNew ? null : row);
        }
    }
}