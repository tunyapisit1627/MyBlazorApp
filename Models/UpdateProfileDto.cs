using System.ComponentModel.DataAnnotations;

namespace MyBlazorApp.Models
{
    public class UpdateProfileDto
    {
        [Required(ErrorMessage = "กรุณากรอกชื่อผู้ใช้")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "กรุณากรอกอีเมล")]
        [EmailAddress(ErrorMessage = "รูปแบบอีเมลไม่ถูกต้อง")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "กรุณากรอกรหัสผ่าน")]
        [MinLength(6, ErrorMessage = "รหัสผ่านต้องมีความยาวอย่างน้อย 6 ตัวอักษร")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "กรุณายืนยันรหัสผ่าน")]
        [Compare("Password", ErrorMessage = "รหัสผ่านไม่ตรงกัน")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // ==========================================================
        // คุณสมบัติที่เพิ่ม/แก้ไข:
        // ==========================================================

        [Required(ErrorMessage = "กรุณากรอกคำนำหน้า")]
        public string Prefix { get; set; } = string.Empty; // เพิ่มเข้ามา

        [Required(ErrorMessage = "กรุณากรอกชื่อจริง")]
        public string FirstName { get; set; } = string.Empty; // เพิ่มเข้ามา

        [Required(ErrorMessage = "กรุณากรอกนามสกุล")]
        public string LastName { get; set; } = string.Empty; // เพิ่มเข้ามา
        [Required(ErrorMessage = "กรุณากรอกเบอร์โทร")]
        public string Tel { get; set; } = string.Empty; // เพิ่มเข้ามา

        [Required(ErrorMessage = "กรุณาเลือกกลุ่มผู้ใช้งาน")]
        public string UserGroup { get; set; } = string.Empty; // เปลี่ยนชื่อจาก UserRole เป็น UserGroup

        // สำหรับทุกกลุ่ม: รหัสโรงเรียน
        [Required(ErrorMessage = "กรุณาเลือกโรงเรียน")] // ถ้าทุกกลุ่มต้องเลือกโรงเรียน
        public string? SchoolCode { get; set; }

        // สำหรับกลุ่ม manager: ประเภทผู้บริหาร
        public string? ManagementType { get; set; } // "ผู้บริหาร", "หัวหน้าระดับ", "ครูประจำชั้น"
                                                    // ใช้ string? เพราะเป็น conditional
        public string? ProfileImageUrl { get; set; }

        // สำหรับหัวหน้าระดับ / ครูประจำชั้น (ทั้ง manager และ user): ระดับชั้น
        public string? LevelId { get; set; }// ใช้ int? เพราะเป็น conditional
        // สำหรับครูประจำชั้น (ทั้ง manager และ user): ห้องเรียน
        public int? RoomId { get; set; } // ใช้ int? เพราะเป็น conditional

        // สำหรับกลุ่ม user (ประเภทนักเรียน): รหัสนักเรียน
        public string? StudentCode { get; set; } // ใช้ string? เพราะเป็น conditional
    }
    public class ProfileImageDto
    {
        public string? Base64Image { get; set; }
    }
}