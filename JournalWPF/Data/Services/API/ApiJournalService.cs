using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Grades;
using JournalDTO.DTOs.Lessons;
using JournalWPF.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace JournalWPF.Data.Services.API
{
    public class ApiJournalService : IJournalService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public ApiJournalService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<List<SubjectDTO>> GetSubjectsByGroupAsync(int groupId)
        {
            var response = await _httpClient.GetAsync($"api/Journal/groups/{groupId}/subjects");
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<List<SubjectDTO>>(_jsonOptions) ?? new();
            return new();
        }
        public async Task<List<DateTime>> GetLessonDatesAsync(int groupId, int subjectId)
        {
            var response = await _httpClient.GetAsync($"api/Lesson/group/{groupId}/subject/{subjectId}");
            if (response.IsSuccessStatusCode)
            {
                var lessons = await response.Content.ReadFromJsonAsync<List<LessonDTO>>(_jsonOptions);
                var dates = new List<DateTime>();
                if (lessons != null)
                {
                    foreach (var lesson in lessons)
                    {
                        if (!dates.Contains(lesson.Date.Date))
                            dates.Add(lesson.Date.Date);
                    }
                }
                return dates;
            }
            return new();
        }
        public async Task<List<StudentGradeDTO>> GetJournalGradesAsync(int groupId, int subjectId)
        {
            var response = await _httpClient.GetAsync($"api/Grade/report?groupId={groupId}&subjectId={subjectId}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<StudentGradeDTO>>(_jsonOptions) ?? new();
            }
            return new();
        }
        public async Task<bool> SaveGradeAsync(int lessonId, List<CreateGradeDTO> gradesDto)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/Grade/lesson/{lessonId}", gradesDto, _jsonOptions);
            return response.IsSuccessStatusCode;
        }
        public async Task<List<StudentGradeDTO>> GetStudentGradesBySubjectAsync(int subjectId)
        {
            var response = await _httpClient.GetAsync($"api/Grade/my/subject/{subjectId}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<StudentGradeDTO>>(_jsonOptions) ?? new();
            }

            return new List<StudentGradeDTO>();
        }
    }
}