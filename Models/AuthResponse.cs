namespace MyBlazorApp.Models
{
    public class AuthResponse
    {
        public bool IsAuthSuccessful { get; set; }
        public string? ErrorMessage { get; set; }
        public string? Token { get; set; }
        public string? RefreshToken { get; set; }
        public string? Username { get; set; }
        public string? UserGroup { get; set; }
        public string? Message { get; set; } 
        public bool IsPinSet { get; set; } // New property to indicate if a PIN is set
    }
}