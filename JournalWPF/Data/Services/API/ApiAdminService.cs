using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Admin;
using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Common;
using JournalDTO.DTOs.Lessons;
using JournalDTO.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace JournalWPF.Data.Services.API
{
    public class ApiAdminService : IAdminService
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public ApiAdminService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<List<SubjectDTO>> GetSubjectsAsync()
        {
            var response = await _httpClient.GetAsync($"api/Admin/subjects");

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Не удалось получить список дисциплин. Код: {response.StatusCode}");

            return await response.Content.ReadFromJsonAsync<List<SubjectDTO>>(_jsonOptions) ?? new();
        }

        public async Task SaveSubjectAsync(SubjectDTO subject)
        {
            
            HttpResponseMessage response;

            if (subject.Id == 0)
            {
                response = await _httpClient.PostAsJsonAsync($"api/Admin/subjects", subject, _jsonOptions);
            }
            else
            {
                response = await _httpClient.PutAsJsonAsync($"api/Admin/subjects/{subject.Id}", subject, _jsonOptions);
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка сохранения дисциплины: {error}");
            }
        }

        public async Task DeleteSubjectAsync(int subjectId)
        {
            var response = await _httpClient.DeleteAsync($"api/Admin/subjects/{subjectId}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка удаления дисциплины: {error}");
            }
        }

        public async Task<List<GroupDTO>> GetGroupsAsync()
        {
            var response = await _httpClient.GetAsync($"api/Common/groups");

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Не удалось получить список специальностей/групп. Код: {response.StatusCode}");

            return await response.Content.ReadFromJsonAsync<List<GroupDTO>>(_jsonOptions) ?? new();
        }

        public async Task SaveGroupAsync(GroupDTO group)
        {
            HttpResponseMessage response;

            if (group.Id == 0)
            {
                response = await _httpClient.PostAsJsonAsync($"api/Admin/groups", group, _jsonOptions);
            }
            else
            {
                response = await _httpClient.PutAsJsonAsync($"api/Admin/groups/{group.Id}", group, _jsonOptions);
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка сохранения группы/специальности: {error}");
            }
        }

        public async Task DeleteGroupAsync(int groupId)
        {
            var response = await _httpClient.DeleteAsync($"api/Admin/groups/{groupId}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка удаления группы/специальности: {error}");
            }
        }

        public async Task SaveUserAsync(RegisterRequestDTO user, bool isNewUser)
        {
            HttpResponseMessage response;

            if (isNewUser)
            {
                user.Password = "Passw0rd";
                response = await _httpClient.PostAsJsonAsync($"api/Admin/users", user, _jsonOptions);
            }
            else
            {
                response = await _httpClient.PutAsJsonAsync($"api/Admin/users/{user.Login}", user, _jsonOptions);
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка сохранения пользователя: {error}");
            }
        }

        public async Task DeleteUserAsync(string userLogin)
        {
            var response = await _httpClient.DeleteAsync($"api/Admin/users/{userLogin}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка удаления пользователя: {error}");
            }
        }

        public async Task<List<LogDTO>> GetLogsAsync()
        {
            var response = await _httpClient.GetAsync($"api/Admin/logs");

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Не удалось загрузить системные логи. Код: {response.StatusCode}");

            return await response.Content.ReadFromJsonAsync<List<LogDTO>>(_jsonOptions) ?? new();
        }

        public async Task<bool> ClearLogsAsync()
        {
            var response = await _httpClient.PostAsync($"api/Admin/logs/clear", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<List<LessonDTO>> GetLessonsByGroupAndDateAsync(int groupId, DateTime date)
        {
            string formattedDateStart = date.ToString("yyyy-MM-dd");
            string formattedDateEnd = date.AddDays(1).ToString("yyyy-MM-dd");

            var response = await _httpClient.GetAsync($"api/Lesson/group/{groupId}?startDate={formattedDateStart}&endDate={formattedDateEnd}");

            if (response.IsSuccessStatusCode)
            {
                // ИСПРАВЛЕНО: Добавлен маппинг через _jsonOptions для корректного чтения ответа от API
                return await response.Content.ReadFromJsonAsync<List<LessonDTO>>(_jsonOptions) ?? new List<LessonDTO>();
            }

            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Не удалось загрузить расписание: {error}");
        }

        public async Task<bool> SaveLessonAsync(object lessonData, int lessonId)
        {
            HttpResponseMessage response;

            if (lessonId == 0)
            {
                // ИСПРАВЛЕНО: Добавлен _jsonOptions. Теперь CreateLessonDTO улетает в camelCase
                response = await _httpClient.PostAsJsonAsync($"api/Lesson", lessonData, _jsonOptions);
            }
            else
            {
                // ИСПРАВЛЕНО: Добавлен _jsonOptions. Теперь UpdateLessonDTO улетает в camelCase
                response = await _httpClient.PutAsJsonAsync($"api/Lesson/{lessonId}", lessonData, _jsonOptions);
            }

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Ошибка при сохранении занятия: {error}");
        }

        public async Task<bool> DeleteLessonAsync(int lessonId)
        {
            var response = await _httpClient.DeleteAsync($"api/Lesson/{lessonId}");

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Ошибка при удалении занятия: {error}");
        }
        public async Task<List<SubjectDTO>> GetSubjectsByTeacherAsync(int teacherId)
        {
            var response = await _httpClient.GetAsync($"api/admin/teachers/{teacherId}/subjects");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<List<SubjectDTO>>(_jsonOptions) ?? new List<SubjectDTO>();
            }
            return new List<SubjectDTO>();
        }

        public async Task<bool> AssignSubjectToTeacherAsync(int teacherId, int subjectId)
        {
            // Передаем пустой контент, так как ID находятся в самом URL
            var response = await _httpClient.PostAsync($"api/admin/teachers/{teacherId}/subjects/{subjectId}", null);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RemoveSubjectFromTeacherAsync(int teacherId, int subjectId)
        {
            var response = await _httpClient.DeleteAsync($"api/admin/teachers/{teacherId}/subjects/{subjectId}");
            return response.IsSuccessStatusCode;
        }
        public async Task SaveSpecialityAsync(SpecialityDTO speciality)
        {
            HttpResponseMessage response;

            if (speciality.Id == 0)
            {
                response = await _httpClient.PostAsJsonAsync($"api/Admin/specialities", speciality, _jsonOptions);
            }
            else
            {
                response = await _httpClient.PutAsJsonAsync($"api/Admin/specialities/{speciality.Id}", speciality, _jsonOptions);
            }

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка сохранения специальности: {error}");
            }
        }

        public async Task DeleteSpecialityAsync(int specialityId)
        {
            var response = await _httpClient.DeleteAsync($"api/Admin/specialities/{specialityId}");

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка удаления специальности: {error}");
            }
        }
    }
}