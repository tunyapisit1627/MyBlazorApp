using System.Net.Http.Json;
using MyBlazorApp.Models;

namespace MyBlazorApp.Services
{
    public class LookupClientService
    {
         private readonly HttpClient _httpClient;

        public LookupClientService(HttpClient authHttpClient)
        {
            _httpClient = authHttpClient;
        }

        public async Task<List<SystemSettingDto>> GetSchoolsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<SystemSettingDto>>("api/Lookup/schools") ?? new List<SystemSettingDto>();
        }

        public async Task<List<LevelDto>> GetLevelsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<LevelDto>>("api/Lookup/levels") ?? new List<LevelDto>();
        }

        public async Task<List<RoomDto>> GetRoomsByLevelAsync(int levelId)
        {
            return await _httpClient.GetFromJsonAsync<List<RoomDto>>($"api/Lookup/rooms/by-level/{levelId}") ?? new List<RoomDto>();
        }
        public async Task<List<StudentDto>> GetStudentsBySchoolCodeAsync(string schoolCode)
        {
            return await _httpClient.GetFromJsonAsync<List<StudentDto>>($"api/Lookup/students/by-school-code/{schoolCode}") ?? new List<StudentDto>();
        }
    }
}