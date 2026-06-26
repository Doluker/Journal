using JournalWPF.Data.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JournalWPF.Data.Services.API
{
    public class ApiLessonService:ILessonService
    {
        private readonly HttpClient _httpClient;
        public ApiLessonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<bool> AutoGenerateScheduleAsync(object requestBody)
        {

            try
            {
                string json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PostAsync($"api/Lesson/auto-generate", content);

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }

                // Если бэк вернул ошибку (например, BadRequest 400) — парсим сообщение об ошибке
                string errorJson = await response.Content.ReadAsStringAsync();
                var errorObj = JsonSerializer.Deserialize<Dictionary<string, string>>(errorJson);
                string message = errorObj != null && errorObj.ContainsKey("message") ? errorObj["message"] : "Неизвестная ошибка сервера";

                throw new Exception(message);
            }
            catch (Exception ex)
            {
                // Прокидываем ошибку во ViewModel, чтобы там отобразился красивый MessageBox
                throw new Exception($"Ошибка при работе с сетью: {ex.Message}");
            }
        }
    }
}
