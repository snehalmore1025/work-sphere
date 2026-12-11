
using WorkSphere.Web.Models;

namespace WorkSphere.Web.Interfaces
{
    public interface IPersonRepository
    {
        Task<IEnumerable<Person>> GetAllAsync();
        Task<IEnumerable<Person>> GetByHRAsync(string hrUserId);
        Task<Person?> GetByIdAsync(int personId);

        Task AddAsync(Person person);

        Task UpdateAsync(Person person);

        Task DeleteAsync(int personId);

        Task<IEnumerable<Person>> SearchAsync(string name);
    }
}
