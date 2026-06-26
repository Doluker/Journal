using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Grades;
using JournalWPF.Core;
using JournalWPF.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Notifications.Wpf;

namespace JournalWPF.ViewModels.Teacher
{
    public class JournalViewModel : ObservableObject
    {
        private readonly IJournalService _journalService;
        private readonly IAdminService _adminService;
        private readonly ICommonService _commonService;
        private readonly INotificationManager _notificationManager;
        private GroupDTO _group;
        private List<GradeDTO> _gradesDictionary = new();

        private List<SubjectDTO> _teacherSubjects;
        // Список доступных преподавателю дисциплин для выпадающего списка (ComboBox)
        public List<SubjectDTO> TeacherSubjects
        {
            get => _teacherSubjects;
            set => SetProperty(ref _teacherSubjects, value);
        }

        private SubjectDTO _selectedSubject;
        // Текущая выбранная пользователем дисциплина; автоматически инициирует загрузку ведомости оценок
        public SubjectDTO SelectedSubject
        {
            get => _selectedSubject;
            set
            {
                if (SetProperty(ref _selectedSubject, value) && _selectedSubject != null)
                {
                    CurrentSubject = _selectedSubject.Value;
                    _ = LoadJournalDataAsync();
                }
            }
        }

        private List<DateTime> _lessonDates;
        // Список дат проведения занятий, выступающий в качестве динамических заголовков столбцов журнала
        public List<DateTime> LessonDates
        {
            get => _lessonDates;
            set => SetProperty(ref _lessonDates, value);
        }

        private ObservableCollection<StudentGradeDTO> _studentGrades;
        // Сводный список студентов группы с их оценками, привязанный к основному DataGrid
        public ObservableCollection<StudentGradeDTO> StudentGrades
        {
            get => _studentGrades;
            set => SetProperty(ref _studentGrades, value);
        }

        private string _currentSubject;
        // Текстовый статус-заголовок журнала ("Выберите дисциплину", "Загрузка данных...")
        public string CurrentSubject
        {
            get => _currentSubject;
            set => SetProperty(ref _currentSubject, value);
        }

        private string _groupCode;
        // Строка с кодом текущей открытой учебной группы для шапки интерфейса
        public string GroupCode
        {
            get => _groupCode;
            set => SetProperty(ref _groupCode, value);
        }

        public JournalViewModel(
            IJournalService journalService,
            ICommonService commonService,
            IAdminService lessonService,
            INotificationManager notificationManager)
        {
            _journalService = journalService;
            _commonService = commonService;
            _adminService = lessonService;
            _notificationManager = notificationManager;

            LessonDates = new List<DateTime>();
            StudentGrades = new ObservableCollection<StudentGradeDTO>();
            TeacherSubjects = new List<SubjectDTO>();
            CurrentSubject = "Выберите дисциплину из списка";
        }

        // Внешний метод инициализации контекста журнала при переходе на экран конкретной группы
        public async void SetGroup(GroupDTO group)
        {
            if (group == null) return;

            _group = group;
            GroupCode = $"Группа {_group.Code}";

            TeacherSubjects = new List<SubjectDTO>();
            StudentGrades.Clear();
            LessonDates.Clear();
            CurrentSubject = "Загрузка данных...";

            await LoadInitialDataAsync();
        }

        // Первичная подгрузка справочника возможных идентификаторов оценок и списка учебных предметов
        private async Task LoadInitialDataAsync()
        {
            try
            {
                _gradesDictionary = await _commonService.GetGradesAsync() ?? new();
                var subjects = await _commonService.GetSubjectsAsync();

                if (subjects != null && subjects.Any())
                {
                    TeacherSubjects = subjects;
                    CurrentSubject = "Выберите дисциплину";
                }
                else
                {
                    CurrentSubject = "Дисциплины не найдены";
                }
            }
            catch (Exception)
            {
                CurrentSubject = "Ошибка получения данных";
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить справочники и список дисциплин!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Загрузка дат занятий и матрицы выставленных оценок с автоматическим выравниванием пустых ячеек
        private async Task LoadJournalDataAsync()
        {
            if (_group == null || SelectedSubject == null) return;

            try
            {
                var dates = await _journalService.GetLessonDatesAsync(_group.Id, SelectedSubject.Id);
                LessonDates = dates.OrderBy(d => d).ToList();

                var report = await _journalService.GetJournalGradesAsync(_group.Id, SelectedSubject.Id);
                if (report != null)
                {
                    int requiredCount = LessonDates.Count;

                    foreach (var student in report)
                    {
                        if (student.Grades == null) student.Grades = new List<string>();

                        while (student.Grades.Count < requiredCount)
                        {
                            student.Grades.Add("");
                        }

                        student.Grade = CalculateAverageGrade(student);
                    }
                    StudentGrades = new ObservableCollection<StudentGradeDTO>(report);
                }
                else
                {
                    StudentGrades.Clear();
                }
            }
            catch (Exception)
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось загрузить ведомость оценок группы!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Валидация введенного значения, поиск идентификатора пары в расписании и сохранение оценки через API
        public async Task SaveStudentGradeAsync(int studentId, DateTime date, string newValue)
        {
            if (_group == null || SelectedSubject == null || StudentGrades == null) return;

            var student = StudentGrades.FirstOrDefault(s => s.StudentId == studentId);
            if (student == null) return;

            int targetGradeId = newValue.Trim() switch
            {
                "5" => 1,
                "4" => 2,
                "3" => 3,
                "2" => 4,
                _ => 0
            };

            if (targetGradeId == 0)
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Внимание",
                    Message = "Некорректное значение оценки!",
                    Type = NotificationType.Warning
                }, expirationTime: TimeSpan.FromSeconds(5));
                return;
            }

            int targetLessonId = await GetLessonIdForDateAsync(date.Date);
            if (targetLessonId == 0)
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = $"Занятие на дату {date:dd.MM} по данной дисциплине не найдено в расписании!",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
                return;
            }

            int dateIndex = LessonDates.IndexOf(date.Date);

            try
            {
                var createGradeDto = new CreateGradeDTO
                {
                    StudentId = studentId,
                    LessonId = targetLessonId,
                    GradeId = targetGradeId,
                    Description = "Выставлено через электронный журнал"
                };

                bool isSaved = await _journalService.SaveGradeAsync(targetLessonId, new List<CreateGradeDTO> { createGradeDto });

                if (isSaved)
                {
                    if (dateIndex >= 0)
                    {
                        while (student.Grades.Count <= dateIndex)
                            student.Grades.Add("");

                        student.Grades[dateIndex] = newValue;
                    }
                    student.Grade = CalculateAverageGrade(student);
                    _ = LoadJournalDataAsync();
                }
                else
                {
                    _notificationManager.Show(new NotificationContent
                    {
                        Title = "Ошибка сервера",
                        Message = "Сервер отклонил сохранение оценки.",
                        Type = NotificationType.Error
                    }, expirationTime: TimeSpan.FromSeconds(5));
                }
            }
            catch (Exception)
            {
                _notificationManager.Show(new NotificationContent
                {
                    Title = "Ошибка",
                    Message = "Не удалось сохранить оценку. Проверьте соединение.",
                    Type = NotificationType.Error
                }, expirationTime: TimeSpan.FromSeconds(5));
            }
        }

        // Вычисление среднего балла студента на основе всех числовых значений в его строке оценок
        private string CalculateAverageGrade(StudentGradeDTO student)
        {
            if (student == null || student.Grades == null || !student.Grades.Any())
                return "-";

            var numericGrades = student.Grades
                .Where(g => double.TryParse(g, out _))
                .Select(double.Parse)
                .ToList();

            if (!numericGrades.Any()) return "-";

            return numericGrades.Average().ToString("F1");
        }

        // Поиск уникального числового ID занятия в базе данных по соответствию даты, группы и названия предмета
        public async Task<int> GetLessonIdForDateAsync(DateTime date)
        {
            if (_group == null || SelectedSubject == null) return 0;
            try
            {
                var lessons = await _adminService.GetLessonsByGroupAndDateAsync(_group.Id, date.Date);

                if (lessons != null)
                {
                    var currentLesson = lessons.FirstOrDefault(l => l.Subject == SelectedSubject.Value);
                    if (currentLesson != null)
                    {
                        return currentLesson.Id;
                    }
                }
            }
            catch (Exception)
            {
                // Подавление внутренней ошибки поиска для корректного возврата дефолтного ID
            }

            return 0;
        }
    }
}