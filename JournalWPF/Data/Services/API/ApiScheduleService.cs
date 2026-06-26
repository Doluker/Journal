using JournalDTO.DTOs.Lessons;
using JournalDTO.DTOs.Schedule;
using JournalWPF.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JournalWPF.Data.Services.API
{
    public class ApiScheduleService : IScheduleService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public ApiScheduleService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<LessonDTO>> GetStudentScheduleAsync(DateTime date)
        {
            string formattedDate = date.ToString("yyyy-MM-dd");
            var response = await _httpClient.GetAsync($"api/Lesson/student-schedule?date={formattedDate}");

            if (!response.IsSuccessStatusCode)
                return new List<LessonDTO>();

            return await response.Content.ReadFromJsonAsync<List<LessonDTO>>(_jsonOptions) ?? new List<LessonDTO>();
        }
        public async Task<List<LessonDTO>> GetTeacherScheduleAsync(DateTime date)
        {
            string formattedDate = date.ToString("yyyy-MM-dd");
            var response = await _httpClient.GetAsync($"api/Lesson/teacher-schedule?date={formattedDate}");

            if (!response.IsSuccessStatusCode)
                return new List<LessonDTO>();

            return await response.Content.ReadFromJsonAsync<List<LessonDTO>>(_jsonOptions) ?? new List<LessonDTO>();
        }
    }
}
