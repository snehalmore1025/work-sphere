
using Dapper;
using System.Data;
using WorkSphere.Web.Data;
using WorkSphere.Web.Interfaces;
using WorkSphere.Web.Models;

namespace WorkSphere.Web.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public PersonRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // 1. Retrieve all persons
        public async Task<IEnumerable<Person>> GetAllAsync()
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            return await connection.QueryAsync<Person>(
                "sp_GetAllPersons",
                commandType: CommandType.StoredProcedure
            );
        }


        public async Task<IEnumerable<Person>> GetByHRAsync(string hrUserId)
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            return await connection.QueryAsync<Person>(
                "sp_GetPersonsForHR",
                new { HRUserId = hrUserId },
                commandType: CommandType.StoredProcedure
            );
        }




        // 2. Retrieve a person using Person ID
        public async Task<Person?> GetByIdAsync(int personId)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            return await connection.QuerySingleOrDefaultAsync<Person>(
                "sp_GetPersonById",
                new { PersonId = personId },
                commandType: CommandType.StoredProcedure
            );
        }

        // 3. Add a new person
        public async Task AddAsync(Person person)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await connection.ExecuteAsync(
                "sp_AddPerson",
                new
                {
                    person.FirstName,
                    person.LastName,
                    person.Email,
                    person.Phone,
                    person.PersonType,
                    person.DepartmentId,
                    person.JobTitle,
                    person.College,
                    person.InternshipEndDate
                },
                commandType: CommandType.StoredProcedure
            );
        }

        // 4. Update an existing person

        public async Task UpdateAsync(Person person)
        {
            await using var connection = _connectionFactory.CreateConnection();
            await connection.OpenAsync();

            await connection.ExecuteAsync(
                "sp_UpdatePerson",
                new
                {
                    person.PersonId,
                    person.FirstName,
                    person.LastName,
                    person.Email,
                    person.Phone,
                    person.DepartmentId,
                    person.JobTitle,
                    person.College,
                    person.InternshipEndDate
                },
                commandType: CommandType.StoredProcedure
            );
        }


        // 5. Delete a person
        public async Task DeleteAsync(int personId)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            await connection.ExecuteAsync(
                "sp_DeletePerson",
                new { PersonId = personId },
                commandType: CommandType.StoredProcedure
            );
        }

        // 6. Search persons by name
        public async Task<IEnumerable<Person>> SearchAsync(string name)
        {
            await using var connection = _connectionFactory.CreateConnection();

            await connection.OpenAsync();

            return await connection.QueryAsync<Person>(
                "sp_SearchPersons",
                new { Name = name },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
