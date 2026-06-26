using JournalDTO.DTOs.Lessons;
using JournalDTO.DTOs.Schedule;
using JournalWPF.Data.Interfaces;
using JournalWPF.ViewModels.Components;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Teacher
{
    public class TeacherScheduleViewModel : BaseScheduleViewModel
    {
        private readonly IScheduleService _scheduleService;

        public TeacherScheduleViewModel(IScheduleService scheduleService, INotificationManager notificationManager)
            : base(notificationManager)
        {
            _scheduleService = scheduleService;
        }

        // Реализация базового метода для получения сырых занятий конкретного преподавателя из API
        protected override async Task<IEnumerable<LessonDTO>> GetRawLessonsAsync(DateTime date)
        {
            return await _scheduleService.GetTeacherScheduleAsync(date);
        }

        // Специфичный для преподавателя маппинг элементов: вместо имени преподавателя выводим целевую учебную группу и тему
        protected override ScheduleItemDTO MapToScheduleItem(LessonDTO lesson, string timeStart, string timeEnd)
        {
            return new ScheduleItemDTO
            {
                TimeStart = timeStart,
                TimeEnd = timeEnd,
                LessonNumber = lesson.Number,
                SubjectName = lesson.Subject,
                LessonType = lesson.LessonType,
                RoomAndGroup = string.IsNullOrWhiteSpace(lesson.Topic)
                    ? $"Группа: {lesson.Group}"
                    : $"Группа: {lesson.Group} • Тема: {lesson.Topic}"
            };
        }
    }
}