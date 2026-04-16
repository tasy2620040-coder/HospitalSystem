using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HospitalSystem.Models;

namespace HospitalSystem.Data
{
    public class HospitalContext : IdentityDbContext<ApplicationUser>
    {
        public HospitalContext(DbContextOptions<HospitalContext> options)
            : base(options) { }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "د. أحمد محمود", Specialization = "باطنة", Phone = "01001234567", Email = "ahmed@hospital.com", JoinDate = new DateTime(2020, 1, 1) },
                new Doctor { Id = 2, Name = "د. سارة علي", Specialization = "أطفال", Phone = "01009876543", Email = "sara@hospital.com", JoinDate = new DateTime(2019, 6, 1) },
                new Doctor { Id = 3, Name = "د. محمد حسن", Specialization = "جراحة", Phone = "01112345678", Email = "mohamed@hospital.com", JoinDate = new DateTime(2021, 3, 1) }
            );

            modelBuilder.Entity<Patient>().HasData(
                new Patient { Id = 1, Name = "علي محمد", Age = 35, Phone = "01011111111", Gender = "ذكر", Address = "القاهرة", RegisteredAt = new DateTime(2023, 1, 10) },
                new Patient { Id = 2, Name = "فاطمة أحمد", Age = 28, Phone = "01022222222", Gender = "أنثى", Address = "الجيزة", RegisteredAt = new DateTime(2023, 2, 15) }
            );
        }
    }
}
