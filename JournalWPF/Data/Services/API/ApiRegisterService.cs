using JournalWPF.Data.Interfaces;
using JournalDTO.DTOs.Auth;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace JournalWPF.Data.Services.API
{
    public class ApiRegisterService : IRegisterService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public ApiRegisterService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task UserRegister(RegisterRequestDTO user, string role)
        {
            try
            {
                user.Role = role;
                var response = await _httpClient.PostAsJsonAsync($"api/Auth/register", user, _jsonOptions);
                if (!response.IsSuccessStatusCode)
                {
                    var errorResult = await response.Content.ReadFromJsonAsync<JsonElement>();
                    if (errorResult.TryGetProperty("message", out var messageProp))
                    {
                        throw new Exception(messageProp.GetString());
                    }
                    throw new Exception("Сервер вернул ошибку при регистрации.");
                }
            }
            catch (Exception ex) when (!(ex is Exception && ex.Source == null))
            {
                throw new Exception($"Ошибка регистрации пользователя: {ex.Message}", ex);
            }
        }
    }
}