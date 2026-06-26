using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Grades;
using JournalDTO.DTOs.Users;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Student
{
    public class MyAcademicPerformanceViewModel : ObservableObject
    {
        private readonly ICommonService _commonService;
        private readonly IAuthService _authService;
        private readonly IJournalService _journalService;
        private readonly INotificationManager _notificationManager;

        private ObservableCollection<DateTime> _allSemesterDates = new();
        // Полный отсортированный список уникальных дат занятий за семестр для динамических колонок таблицы
        public ObservableCollection<DateTime> AllSemesterDates
        {
            get => _allSemesterDates;
            set => SetProperty(ref _allSemesterDates, value);
        }

        private ObservableCollection<SubjectPerformanceDTO> _subjectsPerformance = new();
        // Итоговая коллекция строк успеваемости (название предмета, выровненные оценки и средний балл) для DataGrid
        public ObservableCollection<SubjectPerformanceDTO> SubjectsPerformance
        {
            get => _subjectsPerformance;
            set => SetProperty(ref _subjectsPerformance, value);
        }

        public MyAcademicPerformanceViewModel(
            ICommonService commonService,
            IAuthService authService,
            IJournalService journalService,
            INotificationManager notificationManager)
        {
            _commonService = commonService;
            _authService = authService;
            _journalService = journalService;
            _notificationManager = notificationManager;
        }

        // Асинхронный сбор расписания, сопоставление журнальных оценок студента и расчет сводной матрицы успеваемости
        public async Task LoadPerformanceAsync()
        {
            try
            {
                SubjectsPerformance.Clear();
                AllSemesterDates.Clear();

                var profile = await _authService.GetMyProfile();
                int currentGroupId = 0;

                if (profile is StudentProfileDTO student)
                {
                    var allGroups = await _commonService.GetGroupsAsync() ?? new List<GroupDTO>();
                    var myGroup = allGroups.FirstOrDefault(g => g.Code == student.GroupCode || g.Id.ToString() == student.GroupCode);

                    if (myGroup != null)
                    {
                        currentGroupId = myGroup.Id;
                    }
                }

                if (currentGroupId == 0)
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка",
                        Message = "Не удалось определить числовой ID вашей группы!",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                    return;
                }

                var subjects = await _commonService.GetSubjectsAsync() ?? new List<SubjectDTO>();
                var rawPerformances = new List<(SubjectDTO Subject, List<DateTime> SubjectDates, List<StudentGradeDTO> StudentGrades)>();
                var globalDatesSet = new HashSet<DateTime>();

                // Последовательный опрос API для агрегации дат проведения уроков и ведомостей успеваемости по дисциплинам
                foreach (var subject in subjects)
                {
                    var dates = await _journalService.GetLessonDatesAsync(currentGroupId, subject.Id) ?? new List<DateTime>();
                    if (!dates.Any()) continue;

                    var myGradesList = await _journalService.GetStudentGradesBySubjectAsync(subject.Id) ?? new List<StudentGradeDTO>();

                    foreach (var date in dates)
                    {
                        globalDatesSet.Add(date.Date);
                    }

                    rawPerformances.Add((subject, dates.OrderBy(d => d.Date).ToList(), myGradesList));
                }

                ObservableCollection<DateTime> sortedGlobalDates = new ObservableCollection<DateTime>(globalDatesSet.OrderBy(d => d).ToList());
                AllSemesterDates = sortedGlobalDates;

                // Генерация линейных массивов оценок, выровненных по сквозной хронологической сетке семестра
                foreach (var item in rawPerformances)
                {
                    var alignedGrades = new List<string>();

                    foreach (var globalDate in sortedGlobalDates)
                    {
                        int lessonIndex = item.SubjectDates.FindIndex(d => d.Date == globalDate);

                        if (lessonIndex != -1)
                        {
                            var gradeByOrder = item.StudentGrades.Count > lessonIndex ? item.StudentGrades[lessonIndex] : null;
                            var firstDto = item.StudentGrades.FirstOrDefault();

                            if (firstDto != null && firstDto.Grades != null && lessonIndex < firstDto.Grades.Count && !string.IsNullOrEmpty(firstDto.Grades[lessonIndex]))
                            {
                                alignedGrades.Add(firstDto.Grades[lessonIndex]);
                            }
                            else if (gradeByOrder != null && !string.IsNullOrEmpty(gradeByOrder.Grade))
                            {
                                alignedGrades.Add(gradeByOrder.Grade);
                            }
                            else
                            {
                                alignedGrades.Add("");
                            }
                        }
                        else
                        {
                            alignedGrades.Add("");
                        }
                    }

                    var numericGrades = alignedGrades
                        .Where(g => double.TryParse(g, out _))
                        .Select(double.Parse)
                        .ToList();

                    double avg = numericGrades.Any() ? numericGrades.Average() : 0.0;

                    SubjectsPerformance.Add(new SubjectPerformanceDTO
                    {
                        SubjectTitle = item.Subject.Value,
                        AverageGrade = avg > 0 ? avg.ToString("F1") : "-",
                        Grades = alignedGrades
                    });
                }
            }
            catch (Exception)
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить данные успеваемости!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }
    }
}