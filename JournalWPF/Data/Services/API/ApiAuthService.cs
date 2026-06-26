using JournalDTO.DTOs.Auth;
using JournalDTO.DTOs.Users;
using JournalWPF.Data.Interfaces;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace JournalWPF.Data.Services.API
{
    public class ApiAuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly IUserSession _session;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public ApiAuthService(HttpClient httpClient, IUserSession session)
        {
            _httpClient = httpClient;
            _session = session;
        }

        public async Task<TokenResponseDTO> AuthAsync(LoginRequestDTO request)
        {
            var response = await _httpClient.PostAsJsonAsync($"api/Auth/login", request);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Неверный логин или пароль или сервер недоступен.");
            }

            var result = await response.Content.ReadFromJsonAsync<TokenResponseDTO>(_jsonOptions);
            if (result == null || string.IsNullOrEmpty(result.AccessToken))
            {
                throw new Exception("Ошибка авторизации: пустой токен ответа.");
            }

            _session.Token = result.AccessToken;
            _session.RefreshToken = result.RefreshToken;

            try
            {
                var baseProfileResponse = await _httpClient.GetAsync($"api/Auth/profile");
                if (!baseProfileResponse.IsSuccessStatusCode)
                {
                    throw new Exception("Бэкенд не смог определить базовую роль пользователя.");
                }

                var baseProfile = await baseProfileResponse.Content.ReadFromJsonAsync<RegisterRequestDTO>(_jsonOptions);
                if (baseProfile == null || string.IsNullOrEmpty(baseProfile.Role))
                {
                    throw new Exception("Бэкенд вернул пустую роль.");
                }

                _session.Role = baseProfile.Role;
                _session.Login = baseProfile.Login;
            }
            catch (Exception ex)
            {
                _session.Clear();
                throw new Exception($"Не удалось инициализировать профиль после входа: {ex.Message}");
            }

            return result;
        }

        public async Task<BaseProfileDTO> GetMyProfile()
        {
            var role = _session.Role;
            var token = _session.Token;

            // Убран лишний слэш после базового URL
            string url = $"api/{role}/profile";
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Ошибка получения профиля {role} с сервера (Код: {response.StatusCode})");
            }

            // Читаем в конкретную DTO, но возвращаем как BaseProfileDTO
            switch (role)
            {
                case "Student":
                    var student = await response.Content.ReadFromJsonAsync<StudentProfileDTO>(_jsonOptions);
                    return student ?? throw new Exception("Профиль студента пуст");

                case "Teacher":
                    var teacher = await response.Content.ReadFromJsonAsync<TeacherProfileDTO>(_jsonOptions);
                    return teacher ?? throw new Exception("Профиль преподавателя пуст");

                case "Admin":
                    var admin = await response.Content.ReadFromJsonAsync<AdminProfileDTO>(_jsonOptions);
                    return admin ?? throw new Exception("Профиль админа пуст");

                case "Curator":
                    var curator = await response.Content.ReadFromJsonAsync<CuratorProfileDTO>(_jsonOptions);
                    return curator ?? throw new Exception("Профиль куратора пуст");

                default:
                    throw new Exception($"Неизвестная роль для получения профиля: {role}");
            }
        }

        public async Task<bool> ChangePasswordAsync(ChangePasswordRequestDTO request)
        {
            if (string.IsNullOrEmpty(_session.Token))
            {
                throw new Exception("Сессия истекла или вы не авторизованы.");
            }
            string url = $"api/Auth/change-password";
            var response = await _httpClient.PostAsJsonAsync(url, request, _jsonOptions);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                string errorMessage = !string.IsNullOrEmpty(errorContent)
                    ? errorContent
                    : $"Код ошибки: {response.StatusCode}";

                throw new Exception($"Не удалось изменить пароль: {errorMessage}");
            }
            return true;
        }

        public async Task<TokenResponseDTO> RefreshSessionAsync(string accessToken, string refreshToken)
        {
            try
            {
                var requestBody = new
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken
                };
                string json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PostAsync("api/Auth/refresh", content);
                if (response.IsSuccessStatusCode)
                {
                    string responseJson = await response.Content.ReadAsStringAsync();
                    return JsonSerializer.Deserialize<TokenResponseDTO>(responseJson, _jsonOptions);
                }
                return null;
            }
            catch
            {
                return null;
            }
        }
    }
}