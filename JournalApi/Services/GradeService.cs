using Humanizer;
using JournalApi.Interfaces;
using JournalApi.Models;
using JournalDTO.DTOs.Grades;
using Microsoft.EntityFrameworkCore;

namespace JournalApi.Services;

public class GradeService(DataBaseContext context):IGradeService
{
    private readonly DataBaseContext _context = context;

    public async Task<bool> AddGradesAsync(int lessonId, List<CreateGradeDTO> gradesDto)
    {
        var firstDto = gradesDto.FirstOrDefault();
        if (firstDto == null) return false;
        var lesson = await _context.Lessons.Include(l => l.Group).ThenInclude(g => g.Students)
            .FirstOrDefaultAsync(l => (lessonId == 0 ? l.Date.Date == firstDto.LessonDate.Value.Date : l.Id == lessonId));

        if (lesson == null) return false;

        foreach (var gradeDto in gradesDto)
        {
            var realGrade = await _context.Grades.FindAsync(gradeDto.GradeId);

            if (realGrade == null) continue;

            var existingGrade = await _context.StudentGrades
                .FirstOrDefaultAsync(sg => sg.StudentId == gradeDto.StudentId && sg.LessonId == lesson.Id);

            if (existingGrade != null)
            {
                existingGrade.GradeId = realGrade.Id;
            }
            else
            {
                _context.StudentGrades.Add(new StudentGrade
                {
                    StudentId = gradeDto.StudentId,
                    LessonId = lesson.Id,
                    GradeId = realGrade.Id,
                    Date = lesson.Date
                });
            }
        }
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<List<StudentGradeDTO>> GetGradesForLessonAsync(int lessonId)
    {
        var lesson = await _context.Lessons
            .Include(l => l.Subject)
            .Include(l => l.Group)
                .ThenInclude(g => g.Students)
            .Include(l => l.StudentGrades)
                .ThenInclude(sg => sg.Student)
            .Include(l => l.StudentGrades)
                .ThenInclude(sg => sg.Grade)
            .FirstOrDefaultAsync(l => l.Id == lessonId);

        if (lesson == null) return new List<StudentGradeDTO>();

        var grades = new List<StudentGradeDTO>();

        foreach (var student in lesson.Group.Students)
        {
            var studentGradeEntry = lesson.StudentGrades.FirstOrDefault(sg => sg.StudentId == student.Id);

            grades.Add(new StudentGradeDTO
            {
                StudentId = student.Id,
                StudentSurname = student.Surname,
                StudentName = student.Name,
                StudentPatronymic = student.Patronymic ?? "",
                LessonId = lessonId,
                Subject = lesson.Subject.Value,
                Grade = studentGradeEntry?.Grade.Value ?? "Нет оценки",
                Description = studentGradeEntry?.Description
            });
        }

        return grades;
    }

    public async Task<List<StudentGradeDTO>> GetGradesForStudentBySubjectAsync(int studentId, int subjectId, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.StudentGrades
            .Include(sg => sg.Lesson)
                .ThenInclude(l => l.Subject)
            .Include(sg => sg.Student)
            .Include(sg => sg.Grade)
            .Where(sg => sg.StudentId == studentId && sg.Lesson.SubjectId == subjectId);

        if (startDate.HasValue)
        {
            query = query.Where(sg => sg.Date >= startDate.Value);
        }
        if (endDate.HasValue)
        {
            query = query.Where(sg => sg.Date <= endDate.Value);
        }

        var studentGrades = await query
            .OrderBy(sg => sg.Date)
            .ToListAsync();

        return [.. studentGrades.Select(sg => new StudentGradeDTO
        {
            StudentId = sg.StudentId,
            StudentSurname = sg.Student.Surname,
            StudentName = sg.Student.Name,
            StudentPatronymic = sg.Student.Patronymic ?? "",
            LessonId = sg.LessonId,
            Subject = sg.Lesson.Subject.Value,
            Grade = sg.Grade.Value,
            Description = sg.Description
        })];
    }

    public async Task<Dictionary<string, double>> GetAverageGradesForStudentAsync(int studentId, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.StudentGrades
            .Include(sg => sg.Lesson)
                .ThenInclude(l => l.Subject)
            .Include(sg => sg.Grade)
            .Where(sg => sg.StudentId == studentId);

        if (startDate.HasValue)
        {
            query = query.Where(sg => sg.Date >= startDate.Value);
        }
        if (endDate.HasValue)
        {
            query = query.Where(sg => sg.Date <= endDate.Value);
        }

        var gradeData = await query
            .Select(sg => new
            {
                SubjectName = sg.Lesson.Subject.Value,
                GradeValue = sg.Grade.Value
            })
            .ToListAsync();

        var subjectGrades = gradeData
            .GroupBy(x => x.SubjectName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => ParseGradeValue(x.GradeValue)).Where(v => v.HasValue).Select(v => v.Value).DefaultIfEmpty(0).Average()
            );

        return subjectGrades;
    }

    private static double? ParseGradeValue(string grade)
    {
        return grade switch
        {
            "5" => 5.0,
            "4" => 4.0,
            "3" => 3.0,
            "2" => 2.0,
            "Зачет" => 5.0,
            "Незачет" => 2.0,
            _ => null
        };
    }

    public async Task<List<StudentGradeDTO>> GetGradeReportAsync(int? groupId, int? subjectId, int? studentId, DateTime? startDate, DateTime? endDate)
    {
        if (!groupId.HasValue || !subjectId.HasValue) return new List<StudentGradeDTO>();

        // 1. Получаем список всех уникальных дат занятий для этого предмета и группы (как в шапке WPF)
        var lessonDates = await _context.StudentGrades
            .Where(sg => sg.Lesson.SubjectId == subjectId.Value && sg.Student.GroupId == groupId.Value)
            .Select(sg => sg.Date.Date)
            .Distinct()
            .OrderBy(d => d)
            .ToListAsync();

        // 2. Получаем студентов
        var studentsQuery = _context.Students.Where(s => s.GroupId == groupId.Value);
        if (studentId.HasValue) studentsQuery = studentsQuery.Where(s => s.Id == studentId.Value);
        var students = await studentsQuery.OrderBy(s => s.Surname).ToListAsync();

        // 3. Получаем все оценки
        var allGrades = await _context.StudentGrades
            .Include(sg => sg.Grade)
            .Where(sg => sg.Lesson.SubjectId == subjectId.Value && sg.Student.GroupId == groupId.Value)
            .ToListAsync();

        var report = new List<StudentGradeDTO>();

        foreach (var student in students)
        {
            var studentGrades = allGrades.Where(g => g.StudentId == student.Id).ToList();
            var alignedGrades = new List<string>();

            foreach (var date in lessonDates)
            {
                var gradeForDate = studentGrades.FirstOrDefault(g => g.Date.Date == date);
                alignedGrades.Add(gradeForDate?.Grade?.Value ?? "");
            }
            report.Add(new StudentGradeDTO
            {
                StudentId = student.Id,
                StudentSurname = student.Surname,
                StudentName = student.Name,
                StudentPatronymic = student.Patronymic ?? "",
                Grades = alignedGrades, // Теперь этот массив идеально синхронизирован с шапкой WPF!
                LessonId = studentGrades.FirstOrDefault()?.LessonId ?? 0
            });
        }

        return report;
    }
    public async Task<Dictionary<string, double>> GetAverageGradesForGroupAsync(int groupId, DateTime startDate, DateTime endDate)
    {
        var query = _context.StudentGrades
            .Include(sg => sg.Lesson)
                .ThenInclude(l => l.Subject)
            .Include(sg => sg.Grade)
            .Where(sg => sg.Student.GroupId == groupId && sg.Date >= startDate && sg.Date <= endDate);

        var gradeData = await query
            .Select(sg => new
            {
                SubjectName = sg.Lesson.Subject.Value,
                GradeValue = sg.Grade.Value
            })
            .ToListAsync();

        var subjectGrades = gradeData
            .GroupBy(x => x.SubjectName)
            .ToDictionary(
                g => g.Key,
                g => g.Select(x => ParseGradeValue(x.GradeValue)).Where(v => v.HasValue).Select(v => v.Value).DefaultIfEmpty(0).Average()
            );

        return subjectGrades;
    }
}