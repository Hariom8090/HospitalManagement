using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Doctor name is required")]
        public string Name { get; set; }

        [Required]
        public string Specialization { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Range(0, 50)]
        public int Experience { get; set; }

        [Range(0, 100000)]
        public decimal Fees { get; set; }
    }
}
