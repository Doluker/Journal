using JournalWPF.Core;
using JournalDTO.DTOs.Schedule;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using JournalDTO.DTOs.Lessons;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Components
{
    public abstract class BaseScheduleViewModel : ObservableObject
    {
        private ObservableCollection<DailyScheduleDTO> _weekSchedule;
        // Результирующая коллекция расписания по дням недели для отображения в UI контролах
        public ObservableCollection<DailyScheduleDTO> WeekSchedule
        {
            get => _weekSchedule;
            set => SetProperty(ref _weekSchedule, value);
        }

        protected readonly INotificationManager _notificationManager;

        public BaseScheduleViewModel(INotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
            WeekSchedule = new ObservableCollection<DailyScheduleDTO>();
        }

        // Абстрактный метод получения сырых данных занятий с сервера в зависимости от контекста (для студента или преподавателя)
        protected abstract Task<IEnumerable<LessonDTO>> GetRawLessonsAsync(DateTime date);

        // Абстрактный метод маппинга DTO уровня БД к DTO уровня представления элемента расписания
        protected abstract ScheduleItemDTO MapToScheduleItem(LessonDTO lesson, string timeStart, string timeEnd);

        // Основной алгоритм расчета сетки пар на 7 дней вперед с учетом технологических окон между занятиями
        public async Task LoadScheduleAsync()
        {
            try
            {
                WeekSchedule.Clear();
                DateTime startDate = DateTime.Today;

                for (int i = 0; i < 7; i++)
                {
                    DateTime targetDate = startDate.AddDays(i);
                    if (targetDate.DayOfWeek == DayOfWeek.Sunday) continue;

                    string dayLabel = targetDate.Date == DateTime.Today.Date
                        ? $"Сегодня ({targetDate:dddd, d MMMM})"
                        : targetDate.ToString("dddd, d MMMM");
                    var localLessonsList = new List<ScheduleItemDTO>();

                    var rawLessons = await GetRawLessonsAsync(targetDate);
                    var rawLessonsList = rawLessons?.ToList() ?? new List<LessonDTO>();

                    if (rawLessonsList.Any())
                    {
                        int minLesson = rawLessonsList.Min(l => (int)l.Number);
                        int maxLesson = rawLessonsList.Max(l => (int)l.Number);

                        for (int num = minLesson; num <= maxLesson; num++)
                        {
                            var (timeStart, timeEnd) = GetTimeByLessonNumber(num);
                            var dbLesson = rawLessonsList.FirstOrDefault(l => (int)l.Number == num);

                            if (dbLesson != null)
                            {
                                localLessonsList.Add(MapToScheduleItem(dbLesson, timeStart, timeEnd));
                            }
                            else
                            {
                                localLessonsList.Add(new ScheduleItemDTO
                                {
                                    TimeStart = timeStart,
                                    TimeEnd = timeEnd,
                                    LessonNumber = num,
                                    SubjectName = "Окно",
                                    LessonType = "Свободно",
                                    RoomAndGroup = "Выходите в окно"
                                });
                            }
                        }
                    }
                    var dailyDTO = new DailyScheduleDTO
                    {
                        Date = targetDate,
                        DayOfWeekName = char.ToUpper(dayLabel[0]) + dayLabel.Substring(1),
                        Lessons = localLessonsList
                    };
                    WeekSchedule.Add(dailyDTO);
                }
            }
            catch
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить расписание на неделю!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Вспомогательный метод сопоставления порядкового номера пары и времени её проведения по звонкам
        private (string Start, string End) GetTimeByLessonNumber(int number)
        {
            return number switch
            {
                1 => ("08:30", "10:10"),
                2 => ("10:20", "12:00"),
                3 => ("12:30", "14:10"),
                4 => ("14:20", "16:00"),
                5 => ("16:20", "18:00"),
                6 => ("18:10", "19:50"),
                _ => ("--:--", "--:--")
            };
        }
    }
}