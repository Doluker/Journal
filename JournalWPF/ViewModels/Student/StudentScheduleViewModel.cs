using JournalDTO.DTOs.Lessons;
using JournalDTO.DTOs.Schedule;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using JournalWPF.ViewModels.Components;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Student
{
    public class StudentScheduleViewModel : BaseScheduleViewModel
    {
        private readonly IScheduleService _scheduleService;

        public StudentScheduleViewModel(IScheduleService scheduleService, INotificationManager notificationManager)
            : base(notificationManager)
        {
            _scheduleService = scheduleService;
        }

        // Реализация базового метода для получения сырых занятий конкретного студента из API расписания
        protected override async Task<IEnumerable<LessonDTO>> GetRawLessonsAsync(DateTime date)
        {
            return await _scheduleService.GetStudentScheduleAsync(date);
        }

        // Специфичный для студента маппинг элементов: выводим имя преподавателя и тему занятия, если она заполнена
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
                    ? $"Преподаватель: {lesson.Teacher}"
                    : $"Преп.: {lesson.Teacher} • Тема: {lesson.Topic}"
            };
        }
    }
}