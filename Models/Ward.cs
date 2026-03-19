using System.ComponentModel.DataAnnotations;

namespace HospitalManagement.Models
{
    public class Ward : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ward Name is required")]
        public string WardName { get; set; } = string.Empty;

        [Range(1, 500, ErrorMessage = "Bed Count must be between 1 and 500")]
        public int BedCount { get; set; }

        [Range(0, 500, ErrorMessage = "Available Beds must be between 0 and 500")]
        public int AvailableBeds { get; set; }

        public ICollection<Patient>? Patients { get; set; }

        // 🔥 CUSTOM VALIDATION
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (AvailableBeds > BedCount)
            {
                yield return new ValidationResult(
                    "Available Beds cannot be greater than Bed Count",
                    new[] { nameof(AvailableBeds) }
                );
            }
        }
    }
}