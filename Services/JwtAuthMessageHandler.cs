using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using MyBlazorApp.Models;
namespace MyBlazorApp.Services
{
    public class JwtAuthMessageHandler : DelegatingHandler
    {
        private readonly IMyLocalStorageService _localStorage;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly AuthenticationStateProvider _authenticationStateProvider;

        public JwtAuthMessageHandler(
            IMyLocalStorageService localStorage,
            IHttpClientFactory httpClientFactory,
            AuthenticationStateProvider authenticationStateProvider)
        {
            _localStorage = localStorage;
            _httpClientFactory = httpClientFactory;
            _authenticationStateProvider = authenticationStateProvider;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            // แนบ token ไปกับ request แรก
            var token = await _localStorage.GetItemAsync<string>("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            var response = await base.SendAsync(request, cancellationToken);

            // ตรวจสอบสถานะ 401
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                var refreshToken = await _localStorage.GetItemAsync<string>("refreshToken");

                if (!string.IsNullOrEmpty(refreshToken))
                {
                    // ถ้ามี Refresh Token ให้ลองขอ Token ใหม่
                    var refreshClient = _httpClientFactory.CreateClient("Api");
                    var refreshResponse = await refreshClient.PostAsJsonAsync("api/auth/refresh", new { refreshToken });

                    if (refreshResponse.IsSuccessStatusCode)
                    {
                        // ถ้า refresh สำเร็จ
                        var newAuthResponse = await refreshResponse.Content.ReadFromJsonAsync<AuthResponse>();
                        if (newAuthResponse != null && !string.IsNullOrEmpty(newAuthResponse.Token))
                        {
                            var newRefreshToken = newAuthResponse.RefreshToken ?? string.Empty;
                            // บันทึก Token ใหม่
                            await _localStorage.SetItemAsync("authToken", newAuthResponse.Token);
                            await _localStorage.SetItemAsync("refreshToken", newRefreshToken);
                            

                            // อัปเดต Authorization Header ของ request เดิม
                            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newAuthResponse.Token);

                            // ลองส่ง request เดิมอีกครั้ง
                            return await base.SendAsync(request, cancellationToken);
                        }
                    }
                }

                // ถ้า refresh ไม่สำเร็จ หรือไม่มี Refresh Token
                // ให้ลบ token เก่าออกและบังคับล็อกเอาท์
                await ((CustomAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsLoggedOut();
            }

            return response;
        }
    }
}