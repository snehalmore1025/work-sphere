
using System.ComponentModel.DataAnnotations;

namespace WorkSphere.Web.Models
{
    public class Person
    {
        public int PersonId { get; set; }

        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [StringLength(15)]
        public string? Phone { get; set; }

        [Required]
        public string PersonType { get; set; } = "Employee";

        [Range(1, int.MaxValue)]
        public int DepartmentId { get; set; }

        [StringLength(100)]
        public string? JobTitle { get; set; }

        [StringLength(100)]
        public string? College { get; set; }

        public DateTime? InternshipEndDate { get; set; }

        public string? ResumeName { get; set; }
    }
}
