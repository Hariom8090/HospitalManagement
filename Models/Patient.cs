using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models
{
    public class Patient
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Range(1, 120)]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string Mobile { get; set; } = string.Empty;

        [Required]
        public string Disease { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime AdmitDate { get; set; }

        public DateTime? DischargeDate { get; set; }

        [Required(ErrorMessage = "Please select a ward")]
        public int? WardId { get; set; }

        public Ward? Ward { get; set; }
    }

}
