using JournalDTO.DTOs.Common;
using JournalWPF.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Users;
using System.Text;

namespace JournalWPF.Data.Services.API
{
    public class ApiCommonService :ICommonService
    {
        private readonly HttpClient _httpClient;
        private readonly IUserSession _session;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public ApiCommonService(HttpClient httpClient, IUserSession session)
        {
            _httpClient = httpClient;
            _session = session;
        }

        /// <summary>
        /// Обобщенный метод для отправки GET-запросов к справочникам
        /// </summary>
        private async Task<List<T>> GetDictionaryAsync<T>(string endpoint)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Common/{endpoint}");

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Ошибка сервера ({response.StatusCode}) при получении справочника '{endpoint}'.");
                }

                return await response.Content.ReadFromJsonAsync<List<T>>(_jsonOptions) ?? new List<T>();
            }
            catch (Exception ex)
            {
                throw new Exception($"Не удалось загрузить данные ({endpoint}): {ex.Message}", ex);
            }
        }

        // ==========================================
        // РЕАЛИЗАЦИЯ МЕТОДОВ ИНТЕРФЕЙСА
        // ==========================================

        public async Task<List<SubjectDTO>> GetSubjectsAsync()
        {
            return await GetDictionaryAsync<SubjectDTO>("subjects");
        }

        public async Task<List<SpecialityDTO>> GetSpecialitiesAsync()
        {
            return await GetDictionaryAsync<SpecialityDTO>("specialities");
        }

        public async Task<List<LessonTypeDTO>> GetLessonTypesAsync()
        {
            return await GetDictionaryAsync<LessonTypeDTO>("lesson-types");
        }

        public async Task<List<GradeDTO>> GetGradesAsync()
        {
            return await GetDictionaryAsync<GradeDTO>("grades");
        }

        public async Task<List<GroupDTO>> GetGroupsAsync()
        {
            return await GetDictionaryAsync<GroupDTO>("groups");
        }
        public async Task<List<BaseProfileDTO>> GetStudentsAsync()
        {
            return await GetDictionaryAsync<BaseProfileDTO>("users/students");
        }
        public async Task<List<BaseProfileDTO>> GetEmployeesAsync()
        {
            return await GetDictionaryAsync<BaseProfileDTO>("users/employees");
        }
        public async Task<List<AdminProfileDTO>> GetAdminsAsync()
        {
            return await GetDictionaryAsync<AdminProfileDTO>("users/employees/admins");
        }
        public async Task<List<TeacherProfileDTO>> GetTeachersAsync()
        {
            return await GetDictionaryAsync<TeacherProfileDTO>("users/employees/teachers");
        }
        public async Task<List<CuratorProfileDTO>> GetCuratorsAsync()
        {
            return await GetDictionaryAsync<CuratorProfileDTO>("users/employees/curators");
        }

    }
}