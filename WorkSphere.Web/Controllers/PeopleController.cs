using WorkSphere.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WorkSphere.Web.Interfaces;
using WorkSphere.Web.Models;
using WorkSphere.Web.Services;
using System.Security.Claims;

namespace WorkSphere.Web.Controllers
{
    [Authorize]
    public class PeopleController : Controller
    {
        private readonly IPersonRepository _personRepository;
        private readonly AuditLogService _auditLog;

        public PeopleController(
            IPersonRepository personRepository,
            AuditLogService auditLog)
        {
            _personRepository = personRepository;
            _auditLog = auditLog;
        }

        // ADMIN, HR AND VIEWER: View employee/intern records

        // ADMIN, HR AND VIEWER: View employee/intern records
        [Authorize(Roles = "Admin,HR,Viewer")]

        // ADMIN, HR AND VIEWER: Display employee/intern records
        [Authorize(Roles = "Admin,HR,Viewer")]
        [HttpGet]
        public async Task<IActionResult> Index(string type = "Employee")
        {
            if (!IsValidPersonType(type))
                return BadRequest();

            type = type.Trim();

            IEnumerable<Person> people;

            if (User.IsInRole("Admin") || User.IsInRole("Viewer"))
            {
                // Admin and Viewer can retrieve all records.
                people = await _personRepository.GetAllAsync();
            }
            else if (User.IsInRole("HR"))
            {
                // HR can retrieve only assigned records.
                string? hrUserId = User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrWhiteSpace(hrUserId))
                    return Forbid();

                people = await _personRepository.GetByHRAsync(hrUserId);
            }
            else
            {
                return Forbid();
            }

            // Filter employees and interns using PersonType.
            var filteredPeople = people
                .Where(p => string.Equals(
                    p.PersonType,
                    type,
                    StringComparison.OrdinalIgnoreCase))
                .ToList();

            ViewBag.PersonType = type;

            return View(filteredPeople);
        }


        // ADMIN, HR AND VIEWER: View individual record
        [Authorize(Roles = "Admin,HR,Viewer")]
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
                return BadRequest();

            var person = await _personRepository.GetByIdAsync(id);

            if (person == null)
                return NotFound();

            return View(person);
        }

        // ADMIN AND HR: Display creation form
        [Authorize(Roles = "Admin,HR")]
        [HttpGet]
        public IActionResult Create(string type = "Employee")
        {
            if (!IsValidPersonType(type))
                return BadRequest();

            type = type.Trim();

            ViewBag.Departments = GetDepartments();
            ViewBag.PersonType = type;

            return View(new Person { PersonType = type });
        }

        // ADMIN AND HR: Save new record
        [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Person person)
        {
            if (!IsValidPersonType(person.PersonType))
                return BadRequest();

            person.PersonType = person.PersonType.Trim();

            if (!ModelState.IsValid)
            {
                ViewBag.Departments = GetDepartments();
                ViewBag.PersonType = person.PersonType;

                return View(person);
            }

            await _personRepository.AddAsync(person);

            await _auditLog.LogAsync(
                User.Identity?.Name,
                "CREATE",
                $"Created {person.PersonType}: " +
                $"{person.FirstName} {person.LastName}");

            TempData["Success"] = "Record created successfully.";

            return RedirectToAction(
                nameof(Index),
                new { type = person.PersonType });
        }

        // ADMIN AND HR: Display edit form
        [Authorize(Roles = "Admin,HR")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
                return BadRequest();

            var person = await _personRepository.GetByIdAsync(id);

            if (person == null)
                return NotFound();

            ViewBag.Departments = GetDepartments();

            return View(person);
        }

        // ADMIN AND HR: Update record
        [Authorize(Roles = "Admin,HR")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Person person)
        {
            if (id <= 0 || id != person.PersonId)
                return BadRequest();

            var existingPerson =
                await _personRepository.GetByIdAsync(id);

            if (existingPerson == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Departments = GetDepartments();

                return View(person);
            }

            // Preserve the original employee/intern classification
            person.PersonType = existingPerson.PersonType;

            await _personRepository.UpdateAsync(person);

            await _auditLog.LogAsync(
                User.Identity?.Name,
                "UPDATE",
                $"Updated person ID: {person.PersonId}");

            TempData["Success"] = "Record updated successfully.";

            return RedirectToAction(
                nameof(Index),
                new { type = person.PersonType });
        }

        // ADMIN ONLY: Display delete confirmation
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest();

            var person = await _personRepository.GetByIdAsync(id);

            if (person == null)
                return NotFound();

            return View(person);
        }


        private async Task<bool> CanAccessPersonAsync(Person person)
        {
            if (User.IsInRole("Admin") || User.IsInRole("Viewer"))
                return true;

            if (!User.IsInRole("HR"))
                return false;

            string? hrUserId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(hrUserId))
                return false;

            var assignedPeople =
                await _personRepository.GetByHRAsync(hrUserId);

            return assignedPeople.Any(
                p => p.PersonId == person.PersonId);
        }


        // ADMIN ONLY: Delete record
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (id <= 0)
                return BadRequest();

            var person = await _personRepository.GetByIdAsync(id);

            if (person == null)
                return NotFound();

            string type = person.PersonType;

            await _personRepository.DeleteAsync(id);

            await _auditLog.LogAsync(
                User.Identity?.Name,
                "DELETE",
                $"Deleted person ID: {id}");

            TempData["Success"] = "Record deleted successfully.";

            return RedirectToAction(
                nameof(Index),
                new { type });
        }

        // Validate allowed person types
        private static bool IsValidPersonType(string? type)
        {
            return string.Equals(
                       type?.Trim(),
                       "Employee",
                       StringComparison.OrdinalIgnoreCase)
                || string.Equals(
                       type?.Trim(),
                       "Intern",
                       StringComparison.OrdinalIgnoreCase);
        }

        // Department dropdown values
        private static List<SelectListItem> GetDepartments()
        {
            return new List<SelectListItem>
            {
                new SelectListItem("Development", "1"),
                new SelectListItem("Testing", "2"),
                new SelectListItem("HR", "3"),
                new SelectListItem("Cybersecurity", "4")
            };
        }
    }
}
