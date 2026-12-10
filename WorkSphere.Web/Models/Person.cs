
namespace WorkSphere.Web.Models
{
    public class Person
    {
        public int PersonId { get; set; }

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        public string PersonType { get; set; } = string.Empty;

        public int DepartmentId { get; set; }

        public string? JobTitle { get; set; }

        public string? College { get; set; }

        public DateTime? InternshipEndDate { get; set; }

        public string? ResumeName { get; set; }
    }
}
