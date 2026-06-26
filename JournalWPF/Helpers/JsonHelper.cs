using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;

namespace JournalWPF.Helpers
{
    public static class JsonHelper
    {
        private static readonly JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals
        };
        public static async Task<T> ReadJsonAsync<T>(string filepath) where T : class
        {
            try
            {
                if (File.Exists(filepath))
                {
                    var json = await File.ReadAllTextAsync(filepath, Encoding.UTF8);
                    Debug.WriteLine("Успешное чтение");
                    return JsonSerializer.Deserialize<T>(json, options);
                }
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении {filepath}: {ex.Message}");
                return null;
            }
        }
        public static async Task WriteJsonAsync<T>(string filepath, T data) 
        {
            try
            {
                var json = JsonSerializer.Serialize(data, options);
                await File.WriteAllTextAsync(filepath, json, Encoding.UTF8);
                Debug.WriteLine("Успешная запись");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка записи в {filepath}: {ex.Message}");
            }
        }
    }
}
