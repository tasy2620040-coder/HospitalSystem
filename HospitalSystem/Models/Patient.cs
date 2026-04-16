using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        [Display(Name = "الاسم")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "العمر مطلوب")]
        [Range(0, 150, ErrorMessage = "العمر يجب أن يكون بين 0 و 150")]
        [Display(Name = "العمر")]
        public int Age { get; set; }

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Display(Name = "رقم الهاتف")]
        public string Phone { get; set; } = "";

        [Display(Name = "الجنس")]
        public string Gender { get; set; } = "ذكر";

        [Display(Name = "العنوان")]
        public string? Address { get; set; }

        [Display(Name = "تاريخ التسجيل")]
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
