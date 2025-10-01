using System.Text.Json.Serialization;

namespace MyBlazorApp.Models
{
    public class ProfileDto
    {
       public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Prefix { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? UserGroup { get; set; }
        public string? SchoolCode { get; set; }
        public string? ManagementType { get; set; }
        
        // นี่คือการแก้ไขที่สำคัญ:
        // ระบุชื่อฟิลด์ใน JSON ที่ตรงกับชื่อในโค้ดของคุณ
        [JsonPropertyName("Level_id")]
        public string? LevelId { get; set; }
        
        public int? RoomId { get; set; }
        public string? StudentCode { get; set; }
        public string? Tel { get; set; }

    }
}