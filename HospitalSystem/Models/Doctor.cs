using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "الاسم مطلوب")]
        [Display(Name = "الاسم")]
        public string Name { get; set; } = "";

        [Required(ErrorMessage = "التخصص مطلوب")]
        [Display(Name = "التخصص")]
        public string Specialization { get; set; } = "";

        [Display(Name = "رقم الهاتف")]
        public string? Phone { get; set; }

        [Display(Name = "البريد الإلكتروني")]
        [EmailAddress(ErrorMessage = "بريد إلكتروني غير صحيح")]
        public string? Email { get; set; }

        [Display(Name = "تاريخ الالتحاق")]
        public DateTime JoinDate { get; set; } = DateTime.Now;

        public ICollection<Appointment>? Appointments { get; set; }
    }
}
