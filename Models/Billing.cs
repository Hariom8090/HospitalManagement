using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace HospitalManagement.Models
{
    public class Billing
    {
        public int Id { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Range(0, 50000)]
        public decimal DoctorFee { get; set; }

        [Range(0, 50000)]
        public decimal BedCharges { get; set; }

        [Range(0, 50000)]
        public decimal MedicineCharges { get; set; }

        [Range(0, 50000)]
        public decimal TestCharges { get; set; }

        public decimal TotalAmount { get; set; }
        [VailidateNaver]
        public Patient Patient { get; set; }
    }
}
