using System.Text.Json;
using Microsoft.Maui.Storage;
using MyBlazorApp.Services;

namespace MyBlazorApp.Services
{
    public class MauiLocalStorageService : IMyLocalStorageService
    {
        public Task SetItemAsync<T>(string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            Preferences.Set(key, json);
            return Task.CompletedTask;
        }

        public Task<T?> GetItemAsync<T>(string key)
        {
            var json = Preferences.Get(key, null);
            if (string.IsNullOrEmpty(json))
            {
                return Task.FromResult<T?>(default);
            }
            
            var value = JsonSerializer.Deserialize<T>(json);
            return Task.FromResult(value);
        }

        public Task RemoveItemAsync(string key)
        {
            Preferences.Remove(key);
            return Task.CompletedTask;
        }
    }
}