using JournalWPF.Core;

namespace JournalWPF.Models
{
    public class ScheduleRowModel : ObservableObject
    {
        private string _subjectName;
        private string _teacherName;
        private string _lessonType;

        public int? LessonId { get; set; }
        public int PairNumber { get; set; }
        public int? SubjectId { get; set; }
        public DayOfWeek DayOfWeek { get; set; }
        public string DayOfWeekName { get; set; }
        public bool IsEvenWeek { get; set; }
        public string SubjectName
        {
            get => _subjectName;
            set { _subjectName = value; OnPropertyChanged(nameof(SubjectName)); }
        }
        public int? TeacherId { get; set; }

        public string TeacherName
        {
            get => _teacherName;
            set { _teacherName = value; OnPropertyChanged(nameof(TeacherName)); }
        }

        public string LessonType
        {
            get => _lessonType;
            set { _lessonType = value; OnPropertyChanged(nameof(LessonType)); }
        }
        public string Topic { get; set; }
    }
}