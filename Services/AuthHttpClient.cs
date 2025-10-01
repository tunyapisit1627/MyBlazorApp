using System.Net.Http.Headers;
using System.Net.Http.Json;
namespace MyBlazorApp.Services
{
    public class AuthHttpClient
    {
        private readonly HttpClient _httpClient;
        private readonly IMyLocalStorageService _localStorage; // ใช้ของ MAUI

        public AuthHttpClient(HttpClient httpClient, IMyLocalStorageService localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        // คืน HttpClient ที่แนบ Bearer token ให้เรียบร้อย
        public async Task<HttpClient> CreateClientAsync()
        {
            var token = await _localStorage.GetItemAsync<string>("authToken");
            _httpClient.DefaultRequestHeaders.Authorization = null; // เคลียร์ header เก่า

            if (!string.IsNullOrWhiteSpace(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }

            return _httpClient;
        }

        // ฟังก์ชันช่วยดึง JSON จาก API และ Deserialize
        public async Task<T?> GetFromJsonAsync<T>(string url)
        {
            var client = await CreateClientAsync();
            return await client.GetFromJsonAsync<T>(url);
        }
    }
}