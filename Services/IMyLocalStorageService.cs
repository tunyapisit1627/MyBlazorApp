namespace MyBlazorApp.Services
{
    public interface IMyLocalStorageService
    {
        Task SetItemAsync<T>(string key, T value); // Made generic
        Task<T?> GetItemAsync<T>(string key);     // Made generic
        Task RemoveItemAsync(string key);
    }
}