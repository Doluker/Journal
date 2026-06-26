using JournalDTO.DTOs.Common;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalWPF.Models;
using Notifications.Wpf;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace JournalWPF.ViewModels.Admin
{
    public class ScheduleGeneratorViewModel : ObservableObject
    {
        private readonly ICommonService _commonService;
        private readonly ILessonService _lessonService;
        private readonly INotificationManager _notificationManager;

        public event Action<int?, int, string, DateTime, int, ScheduleRowModel> OpenEditorEvent;

        public ObservableCollection<GroupDTO> Groups { get; } = new();

        private int? _selectedGroupId;
        public int? SelectedGroupId
        {
            get => _selectedGroupId;
            set => SetProperty(ref _selectedGroupId, value);
        }

        private DateTime? _startDate = DateTime.Today;
        public DateTime? StartDate
        {
            get => _startDate;
            set => SetProperty(ref _startDate, value);
        }

        private DateTime? _endDate = DateTime.Today.AddMonths(4);
        public DateTime? EndDate
        {
            get => _endDate;
            set => SetProperty(ref _endDate, value);
        }
        public ObservableCollection<ScheduleRowModel> NumeratorSchedule { get; set; } = new();
        public ObservableCollection<ScheduleRowModel> DenominatorSchedule { get; set; } = new();

        private ScheduleRowModel _selectedNumeratorRow;
        public ScheduleRowModel SelectedNumeratorRow
        {
            get => _selectedNumeratorRow;
            set => SetProperty(ref _selectedNumeratorRow, value);
        }

        private ScheduleRowModel _selectedDenominatorRow;
        public ScheduleRowModel SelectedDenominatorRow
        {
            get => _selectedDenominatorRow;
            set => SetProperty(ref _selectedDenominatorRow, value);
        }

        public ICommand EditNumeratorLessonCommand { get; }
        public ICommand EditDenominatorLessonCommand { get; }
        public ICommand GenerateScheduleCommand { get; }

        public ScheduleGeneratorViewModel(ICommonService commonService, ILessonService lessonService, INotificationManager notificationManager)
        {
            _commonService = commonService;
            _lessonService = lessonService;
            _notificationManager = notificationManager;
            EditNumeratorLessonCommand = new RelayCommand(
                _ => { if (SelectedNumeratorRow != null) OpenEditForm(SelectedNumeratorRow); },
                _ => SelectedNumeratorRow != null
            );

            EditDenominatorLessonCommand = new RelayCommand(
                _ => { if (SelectedDenominatorRow != null) OpenEditForm(SelectedDenominatorRow); },
                _ => SelectedDenominatorRow != null
            );
            GenerateScheduleCommand = new RelayCommand(
                _ => _ = OnGenerateScheduleAsync(),
                _ => SelectedGroupId.HasValue && StartDate.HasValue && EndDate.HasValue && StartDate <= EndDate
            );

            InitializeEmptyTemplates();
        }

        // Заполнение таблиц числителя и знаменателя пустыми «окнами» для сетки расписания (6 дней по 6 пар)
        private void InitializeEmptyTemplates()
        {
            NumeratorSchedule.Clear();
            DenominatorSchedule.Clear();

            var days = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday };
            string[] dayNames = { "Понедельник", "Вторник", "Среда", "Четверг", "Пятница", "Суббота" };

            for (int i = 0; i < days.Length; i++)
            {
                for (int pair = 1; pair <= 6; pair++)
                {
                    NumeratorSchedule.Add(new ScheduleRowModel
                    {
                        DayOfWeek = days[i],
                        DayOfWeekName = dayNames[i],
                        PairNumber = pair,
                        IsEvenWeek = false,
                        SubjectName = "— Окно (Занятие не назначено) —",
                        TeacherName = "—",
                        LessonType = "—"
                    });

                    DenominatorSchedule.Add(new ScheduleRowModel
                    {
                        DayOfWeek = days[i],
                        DayOfWeekName = dayNames[i],
                        PairNumber = pair,
                        IsEvenWeek = true,
                        SubjectName = "— Окно (Занятие не назначено) —",
                        TeacherName = "—",
                        LessonType = "—"
                    });
                }
            }
        }

        // Асинхронная предзагрузка списка учебных групп для ComboBox фильтрации
        public async Task LoadInitialDataAsync()
        {
            try
            {
                if (Groups.Any()) return;
                Groups.Clear();
                var loadedGroups = await _commonService.GetGroupsAsync() ?? new List<GroupDTO>();
                foreach (var g in loadedGroups)
                {
                    Groups.Add(g);
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Ошибка загрузки групп!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Вызов внешнего события для открытия модального окна редактирования конкретной ячейки шаблона
        private void OpenEditForm(ScheduleRowModel row)
        {
            var currentGroup = Groups.FirstOrDefault(g => g.Id == SelectedGroupId);
            if (currentGroup == null) return;
            OpenEditorEvent?.Invoke(null, SelectedGroupId.Value, currentGroup.Code, DateTime.Today, row.PairNumber, row);
        }

        // Сбор заполненных ячеек шаблона двух недель и отправка запроса на автоматическую генерацию расписания в периоде
        private async Task OnGenerateScheduleAsync()
        {
            var filledNumerator = NumeratorSchedule.Where(l => l.SubjectId.HasValue && l.TeacherId.HasValue && !string.IsNullOrEmpty(l.LessonType));
            var filledDenominator = DenominatorSchedule.Where(l => l.SubjectId.HasValue && l.TeacherId.HasValue && !string.IsNullOrEmpty(l.LessonType));

            var allTemplateLessons = filledNumerator.Concat(filledDenominator)
                .Select(l => new
                {
                    DayOfWeek = (int)l.DayOfWeek,
                    PairNumber = l.PairNumber,
                    SubjectId = l.SubjectId.Value,
                    TeacherId = l.TeacherId.Value,
                    LessonType = l.LessonType,
                    IsEvenWeek = l.IsEvenWeek
                }).ToList();

            if (!allTemplateLessons.Any())
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Предупреждение",
                    Message = "Вы не настроили ни одного занятия для автозаполнения!",
                    Type = NotificationType.Warning
                }, expirationTime: TimeSpan.FromSeconds(5));
                return;
            }

            var requestBody = new
            {
                GroupId = SelectedGroupId.Value,
                StartDate = StartDate.Value.ToString("yyyy-MM-dd"),
                EndDate = EndDate.Value.ToString("yyyy-MM-dd"),
                TwoWeeksLessons = allTemplateLessons
            };

            try
            {
                var result = await _lessonService.AutoGenerateScheduleAsync(requestBody);
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Успех",
                    Message = "Расписание успешно размножено на весь период!",
                    Type = NotificationType.Information
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Ошибка генерации!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }
    }
}