using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Models
{
    public class Prescription
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الموعد مطلوب")]
        [Display(Name = "الموعد")]
        public int AppointmentId { get; set; }
        public Appointment? Appointment { get; set; }

        [Required(ErrorMessage = "اسم الدواء مطلوب")]
        [Display(Name = "الدواء")]
        public string Medicine { get; set; } = "";

        [Display(Name = "الجرعة")]
        public string? Dosage { get; set; }

        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }

        [Display(Name = "تاريخ الوصفة")]
        public DateTime IssuedAt { get; set; } = DateTime.Now;
    }
}
