using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Display(Name = "Patient")]
        public int PatientId { get; set; }

        [Display(Name = "Doctor")]
        public int DoctorId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime AppointmentDate { get; set; }

        public string? Status { get; set; } // Soru işareti ekledik, boş geçilebilir

        // İlişkili nesneler (Soru işareti ile nullable yaptık, Create hatasını çözer)
        public virtual Patient? Patient { get; set; }
        public virtual Doctor? Doctor { get; set; }
    }
}