using JournalAPI.Interfaces;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Lessons;

namespace JournalAPI.Services
{
    public class AdminService : IAdminService
    {
        private readonly DataBaseContext _context;

        public AdminService(DataBaseContext context)
        {
            _context = context;
        }

        public async Task<List<Log>> GetSystemLogsAsync()
        {
            return await _context.Logs
                .OrderByDescending(l => l.Date)
                .Take(250)
                .ToListAsync();
        }

        public async Task ClearSystemLogsAsync()
        {
            await _context.Logs.ExecuteDeleteAsync();
        }

        public async Task<List<LessonDTO>> GetLessonsByGroupAndDateAsync(int groupId, DateTime date)
        {
            var targetDate = date.Date;

            return await _context.Lessons
                .Include(l => l.Group)
                .Include(l => l.Subject)
                .Include(l => l.Teacher)
                .Include(l => l.LessonType)
                .Where(l => l.GroupId == groupId && l.Date.Date == targetDate)
                .OrderBy(l => l.Number)
                .Select(l => new LessonDTO
                {
                    Id = l.Id,
                    Subject = l.Subject.Value,
                    Teacher = $"{l.Teacher.Surname} {l.Teacher.Name} {l.Teacher.Patronymic}".Trim(),
                    Date = l.Date,
                    Group = l.Group.Code,
                    Number = l.Number,
                    LessonType = l.LessonType.Value,
                    Topic = l.Topic,
                    TeacherId = l.TeacherId
                })
                .ToListAsync();
        }

        public async Task CreateLessonAsync(CreateLessonDTO dto)
        {
            var groupExists = await _context.Groups.AnyAsync(g => g.Id == dto.GroupId);
            if (!groupExists) throw new Exception($"Группа с ID {dto.GroupId} не найдена.");

            var subjectExists = await _context.Subjects.AnyAsync(s => s.Id == dto.SubjectId);
            if (!subjectExists) throw new Exception($"Дисциплина с ID {dto.SubjectId} не найдена.");

            var teacherExists = await _context.Employees.AnyAsync(t => t.Id == dto.TeacherId);
            if (!teacherExists) throw new Exception($"Преподаватель с ID {dto.TeacherId} не существует.");

            var lessonTypeExists = await _context.LessonTypes.AnyAsync(t => t.Id == dto.LessonTypeId);
            if (!lessonTypeExists) throw new Exception($"Тип занятия с ID {dto.LessonTypeId} не найден.");

            var isSlotBusy = await _context.Lessons.AnyAsync(l => l.GroupId == dto.GroupId && l.Date.Date == dto.Date.Date && l.Number == dto.Number);
            if (isSlotBusy) throw new Exception($"У группы уже назначена пара №{dto.Number} на эту дату!");

            var lessonEntity = new Lesson
            {
                GroupId = dto.GroupId,
                SubjectId = dto.SubjectId,
                TeacherId = dto.TeacherId,
                Date = dto.Date.Date,
                Number = dto.Number,
                Topic = dto.Topic,
                LessonTypeId = dto.LessonTypeId
            };

            _context.Lessons.Add(lessonEntity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateLessonAsync(int id, UpdateLessonDTO dto)
        {
            var dbLesson = await _context.Lessons.FindAsync(id);
            if (dbLesson == null) throw new Exception("Занятие не найдено в базе данных.");

            var groupExists = await _context.Groups.AnyAsync(g => g.Id == dto.GroupId);
            if (!groupExists) throw new Exception($"Группа с ID {dto.GroupId} не найдена.");

            var subjectExists = await _context.Subjects.AnyAsync(s => s.Id == dto.SubjectId);
            if (!subjectExists) throw new Exception($"Дисциплина с ID {dto.SubjectId} не найдена.");

            var teacherExists = await _context.Employees.AnyAsync(t => t.Id == dto.TeacherId);
            if (!teacherExists) throw new Exception($"Преподаватель с ID {dto.TeacherId} не найден.");

            var lessonTypeExists = await _context.LessonTypes.AnyAsync(t => t.Id == dto.LessonTypeId);
            if (!lessonTypeExists) throw new Exception($"Тип занятия с ID {dto.LessonTypeId} не найден.");

            dbLesson.GroupId = dto.GroupId;
            dbLesson.SubjectId = dto.SubjectId;
            dbLesson.TeacherId = dto.TeacherId;
            dbLesson.Date = dto.Date.Date;
            dbLesson.Number = dto.Number;
            dbLesson.Topic = dto.Topic;
            dbLesson.LessonTypeId = dto.LessonTypeId;

            _context.Lessons.Update(dbLesson);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteLessonAsync(int id)
        {
            var dbLesson = await _context.Lessons.FindAsync(id);
            if (dbLesson == null) throw new Exception("Занятие для удаления не найдено.");

            _context.Lessons.Remove(dbLesson);
            await _context.SaveChangesAsync();
        }
        
        public async Task<List<SubjectDTO>> GetSubjectsByTeacherAsync(int teacherId)
        {
            return await _context.SubjectEmployees
                .Where(se => se.PossibleEmployeeId == teacherId)
                .Select(se => new SubjectDTO
                {
                    Id = se.SubjectId,
                    Value = se.Subject.Value
                })
                .ToListAsync();
        }

        public async Task<bool> AssignSubjectToTeacherAsync(int teacherId, int subjectId)
        {
            bool alreadyExists = await _context.SubjectEmployees
                .AnyAsync(se => se.PossibleEmployeeId == teacherId && se.SubjectId == subjectId);

            if (alreadyExists) return true;
            var newRelation = new SubjectEmployee
            {
                PossibleEmployeeId = teacherId,
                SubjectId = subjectId
            };

            _context.SubjectEmployees.Add(newRelation);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveSubjectFromTeacherAsync(int teacherId, int subjectId)
        {
            var relation = await _context.SubjectEmployees
                .FirstOrDefaultAsync(se => se.PossibleEmployeeId == teacherId && se.SubjectId == subjectId);
            if (relation == null) return false;
            _context.SubjectEmployees.Remove(relation);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}