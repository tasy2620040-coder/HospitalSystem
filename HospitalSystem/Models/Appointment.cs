using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "المريض مطلوب")]
        [Display(Name = "المريض")]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        [Required(ErrorMessage = "الدكتور مطلوب")]
        [Display(Name = "الدكتور")]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [Required(ErrorMessage = "التاريخ مطلوب")]
        [Display(Name = "تاريخ الموعد")]
        public DateTime Date { get; set; } = DateTime.Now;

        [Display(Name = "الحالة")]
        public string Status { get; set; } = "مجدول";

        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }

        public ICollection<Prescription>? Prescriptions { get; set; }
    }
}
