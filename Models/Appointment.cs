using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient is required")]
        public int? PatientId { get; set; }

        [Required(ErrorMessage = "Doctor is required")]
        public int? DoctorId { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        public string? Status { get; set; }  // Set in controller

        // Navigation properties (no validation)
        public Patient? Patient { get; set; }
        public Doctor? Doctor { get; set; }
    }
}