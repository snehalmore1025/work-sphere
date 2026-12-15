
using System.ComponentModel.DataAnnotations;

namespace WorkSphere.Web.Models
{
    // Represents an employee or intern in the WorkSphere application.
    // Its properties map to the columns in the SQL Server Persons table.
    public class Person
    {
        // Unique identifier of the person.
        public int PersonId { get; set; }

        // First name is mandatory.
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        // Last name is mandatory.
        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        // Email must be valid and cannot exceed 100 characters.
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        // Phone number is optional.
        [Phone]
        [StringLength(15)]
        public string? Phone { get; set; }

        // Identifies whether the person is an Employee or Intern.
        [Required]
        [StringLength(20)]
        public string PersonType { get; set; } = "Employee";

        // Department to which the person belongs.
        [Range(1, int.MaxValue)]
        public int DepartmentId { get; set; }

        // Employee's job title, if applicable.
        [StringLength(100)]
        public string? JobTitle { get; set; }

        // College name, mainly applicable to interns.
        [StringLength(100)]
        public string? College { get; set; }

        // Internship end date, if applicable.
        public DateTime? InternshipEndDate { get; set; }

        // Original resume name, if available.
        public string? ResumeName { get; set; }

        // Server-generated filename used for resume storage.
        public string? ResumeStoredName { get; set; }

        // Original uploaded filename.
        public string? ResumeOriginalName { get; set; }

        // MIME content type of the resume.
        public string? ResumeContentType { get; set; }

        // Date and time when the resume was uploaded.
        public DateTime? ResumeUploadedAt { get; set; }
    }
}
