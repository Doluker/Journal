using JournalDTO.DTOs.Common;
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
    public class ApiCuratorService: ICuratorService
    {
        private readonly HttpClient _httpClient;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        public ApiCuratorService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        private async Task<List<T>> GetDictionaryAsync<T>(string endpoint)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Curator/{endpoint}");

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
        public async Task<List<GroupDTO>> GetMyGroupsAsync()
        {
            return await GetDictionaryAsync<GroupDTO>("my-groups");
        }
    }
}
