using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.Extensions.Logging;
using MyBlazorApp.Services;
using Microsoft.Extensions.DependencyInjection;
//using Blazored.LocalStorage;

namespace MyBlazorApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif
		//builder.Services.AddBlazoredLocalStorage();
		builder.Services.AddAuthorizationCore();
		builder.Services.AddTransient<JwtAuthMessageHandler>();
		builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthenticationStateProvider>();
		builder.Services.AddSingleton<IMyLocalStorageService, MauiLocalStorageService>();
		builder.Services.AddScoped<LookupClientService>();
		// HttpClient หลักของแอพ (ชี้ไป API + แนบ Bearer อัตโนมัติ)
		builder.Services
	.AddHttpClient("Api", client =>
	{
		client.BaseAddress = new Uri("https://10.0.2.2:7176/");
	})
	.AddHttpMessageHandler(sp =>
	{
		// ต้องสร้าง handler แบบนี้ เพื่อให้มันเข้าถึง service อื่นๆ ได้
		return new JwtAuthMessageHandler(
			sp.GetRequiredService<IMyLocalStorageService>(),
			sp.GetRequiredService<IHttpClientFactory>(),
			sp.GetRequiredService<AuthenticationStateProvider>());
	})
	.ConfigurePrimaryHttpMessageHandler(() =>
		new HttpClientHandler
		{
			ServerCertificateCustomValidationCallback =
				HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
		});

		// ทำให้ @inject HttpClient Http ได้ “Api” client ตัวนี้
		builder.Services.AddScoped(sp =>
		{
			var factory = sp.GetRequiredService<IHttpClientFactory>();
			return factory.CreateClient("Api");
		});
		builder.Services
	.AddHttpClient("Public", client =>
	{
		client.BaseAddress = new Uri("https://10.0.2.2:7176/");
	});
		return builder.Build();
	}
}
