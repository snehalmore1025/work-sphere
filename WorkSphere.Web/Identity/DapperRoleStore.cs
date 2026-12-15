
using Microsoft.AspNetCore.Identity;
using WorkSphere.Infrastructure.Identity;

namespace WorkSphere.Web.Stores.Identity
{
    public sealed class DapperRoleStore : IRoleStore<IdentityRole>
    {
        private readonly IdentityDbRepository _db;
        private readonly IdentityErrorDescriber _errors;

        public DapperRoleStore(
            IdentityDbRepository db,
            IdentityErrorDescriber errors)
        {
            _db = db;
            _errors = errors;
        }

        public async Task<IdentityResult> CreateAsync(
            IdentityRole role,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            role.Id = string.IsNullOrWhiteSpace(role.Id)
                ? Guid.NewGuid().ToString()
                : role.Id;

            role.ConcurrencyStamp ??= Guid.NewGuid().ToString();

            try
            {
                await _db.ExecuteAsync(
                    "dbo.usp_Identity_Role_Insert",
                    new
                    {
                        role.Id,
                        role.Name,
                        role.NormalizedName,
                        role.ConcurrencyStamp
                    });

                return IdentityResult.Success;
            }
            catch
            {
                return IdentityResult.Failed(_errors.DefaultError());
            }
        }

        public async Task<IdentityResult> UpdateAsync(
            IdentityRole role,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var originalStamp = role.ConcurrencyStamp;
            role.ConcurrencyStamp = Guid.NewGuid().ToString();

            try
            {
                int affected = await _db.ExecuteAsync(
                    "dbo.usp_Identity_Role_Update",
                    new
                    {
                        role.Id,
                        role.Name,
                        role.NormalizedName,
                        role.ConcurrencyStamp,
                        OriginalConcurrencyStamp = originalStamp
                    });

                if (affected != 1)
                {
                    role.ConcurrencyStamp = originalStamp;
                    return IdentityResult.Failed(_errors.ConcurrencyFailure());
                }

                return IdentityResult.Success;
            }
            catch
            {
                role.ConcurrencyStamp = originalStamp;
                return IdentityResult.Failed(_errors.DefaultError());
            }
        }

        public async Task<IdentityResult> DeleteAsync(
            IdentityRole role,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                int affected = await _db.ExecuteAsync(
                    "dbo.usp_Identity_Role_Delete",
                    new
                    {
                        role.Id,
                        role.ConcurrencyStamp
                    });

                return affected == 1
                    ? IdentityResult.Success
                    : IdentityResult.Failed(_errors.ConcurrencyFailure());
            }
            catch
            {
                return IdentityResult.Failed(_errors.DefaultError());
            }
        }

        public Task<string> GetRoleIdAsync(
            IdentityRole role,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(role.Id);
        }

        public Task<string?> GetRoleNameAsync(
            IdentityRole role,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(role.Name);
        }

        public Task SetRoleNameAsync(
            IdentityRole role,
            string? roleName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            role.Name = roleName;
            return Task.CompletedTask;
        }

        public Task<string?> GetNormalizedRoleNameAsync(
            IdentityRole role,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(role.NormalizedName);
        }

        public Task SetNormalizedRoleNameAsync(
            IdentityRole role,
            string? normalizedName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            role.NormalizedName = normalizedName;
            return Task.CompletedTask;
        }

        public Task<IdentityRole?> FindByIdAsync(
            string roleId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return _db.QuerySingleOrDefaultAsync<IdentityRole>(
                "dbo.usp_Identity_Role_GetById",
                new { Id = roleId });
        }

        public Task<IdentityRole?> FindByNameAsync(
            string normalizedRoleName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return _db.QuerySingleOrDefaultAsync<IdentityRole>(
                "dbo.usp_Identity_Role_GetByNormalizedName",
                new { NormalizedName = normalizedRoleName });
        }

        public void Dispose()
        {
        }
    }
}
