
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;

using WorkSphere.Web.Models;
using WorkSphere.Infrastructure.Identity;

namespace WorkSphere.Web.Stores.Identity
{
    public class DapperUserStore :
        IUserStore<ApplicationUser>,
        IUserPasswordStore<ApplicationUser>,
        IUserEmailStore<ApplicationUser>,
        IUserLockoutStore<ApplicationUser>,
        IUserSecurityStampStore<ApplicationUser>,
        IUserRoleStore<ApplicationUser>
    {
        private readonly IdentityDbRepository _repository;
        private readonly IdentityErrorDescriber _errors;

        public DapperUserStore(
            IdentityDbRepository repository,
            IdentityErrorDescriber errors)
        {
            _repository = repository;
            _errors = errors;
        }

        // ==========================================
        // USER STORE
        // ==========================================

        public async Task<IdentityResult> CreateAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.Id = string.IsNullOrWhiteSpace(user.Id)
                ? Guid.NewGuid().ToString()
                : user.Id;

            user.ConcurrencyStamp ??= Guid.NewGuid().ToString();
            user.SecurityStamp ??= Guid.NewGuid().ToString();

            try
            {
                await _repository.ExecuteAsync(
                    "dbo.usp_Identity_User_Insert",
                    new
                    {
                        user.Id,
                        user.UserName,
                        user.NormalizedUserName,
                        user.Email,
                        user.NormalizedEmail,
                        user.EmailConfirmed,
                        user.PasswordHash,
                        user.SecurityStamp,
                        user.ConcurrencyStamp,
                        user.FullName
                    });

                return IdentityResult.Success;
            }
            catch
            {
                return IdentityResult.Failed(
                    _errors.DefaultError());
            }
        }

        // Only ONE UpdateAsync implementation must exist.

        public async Task<IdentityResult> UpdateAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string? originalStamp = user.ConcurrencyStamp;

            user.ConcurrencyStamp = Guid.NewGuid().ToString();

            try
            {
                int affected =
                    await _repository.ExecuteScalarAsync<int>(
                        "dbo.usp_Identity_User_Update",
                        new
                        {
                            user.Id,
                            user.UserName,
                            user.NormalizedUserName,
                            user.Email,
                            user.NormalizedEmail,
                            user.EmailConfirmed,
                            user.PasswordHash,
                            user.SecurityStamp,
                            user.ConcurrencyStamp,
                            user.PhoneNumber,
                            user.PhoneNumberConfirmed,
                            user.TwoFactorEnabled,
                            user.LockoutEnd,
                            user.LockoutEnabled,
                            user.AccessFailedCount,
                            user.FullName,
                            OriginalConcurrencyStamp = originalStamp
                        });

                if (affected != 1)
                {
                    user.ConcurrencyStamp = originalStamp;

                    return IdentityResult.Failed(
                        _errors.ConcurrencyFailure());
                }

                return IdentityResult.Success;
            }
            catch
            {
                user.ConcurrencyStamp = originalStamp;

                return IdentityResult.Failed(
                    _errors.DefaultError());
            }
        }

        public async Task<IdentityResult> DeleteAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await _repository.ExecuteAsync(
                    "dbo.usp_Identity_User_Delete",
                    new { user.Id });

                return IdentityResult.Success;
            }
            catch
            {
                return IdentityResult.Failed(
                    _errors.DefaultError());
            }
        }

        public Task<string> GetUserIdAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.Id);
        }

        public Task<string?> GetUserNameAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.UserName);
        }

        public Task SetUserNameAsync(
            ApplicationUser user,
            string? userName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.UserName = userName;

            return Task.CompletedTask;
        }

        public Task<string?> GetNormalizedUserNameAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.NormalizedUserName);
        }

        public Task SetNormalizedUserNameAsync(
            ApplicationUser user,
            string? normalizedName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.NormalizedUserName = normalizedName;

            return Task.CompletedTask;
        }

        public async Task<ApplicationUser?> FindByIdAsync(
            string userId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await _repository
                .QuerySingleOrDefaultAsync<ApplicationUser>(
                    "dbo.usp_Identity_User_GetById",
                    new { Id = userId });
        }

        public async Task<ApplicationUser?> FindByNameAsync(
            string normalizedUserName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await _repository
                .QuerySingleOrDefaultAsync<ApplicationUser>(
                    "dbo.usp_Identity_User_GetByNormalizedUserName",
                    new
                    {
                        NormalizedUserName = normalizedUserName
                    });
        }

        // ==========================================
        // PASSWORD STORE
        // ==========================================

        public Task SetPasswordHashAsync(
            ApplicationUser user,
            string? passwordHash,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.PasswordHash = passwordHash;

            return Task.CompletedTask;
        }

        public Task<string?> GetPasswordHashAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.PasswordHash);
        }

        public Task<bool> HasPasswordAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(
                user.PasswordHash != null);
        }

        // ==========================================
        // EMAIL STORE
        // ==========================================

        public Task SetEmailAsync(
            ApplicationUser user,
            string? email,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.Email = email;

            return Task.CompletedTask;
        }

        public Task<string?> GetEmailAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.Email);
        }

        public Task<bool> GetEmailConfirmedAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.EmailConfirmed);
        }

        public Task SetEmailConfirmedAsync(
            ApplicationUser user,
            bool confirmed,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.EmailConfirmed = confirmed;

            return Task.CompletedTask;
        }

        public async Task<ApplicationUser?> FindByEmailAsync(
            string normalizedEmail,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await _repository
                .QuerySingleOrDefaultAsync<ApplicationUser>(
                    "dbo.usp_Identity_User_GetByNormalizedEmail",
                    new
                    {
                        NormalizedEmail = normalizedEmail
                    });
        }

        public Task<string?> GetNormalizedEmailAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.NormalizedEmail);
        }

        public Task SetNormalizedEmailAsync(
            ApplicationUser user,
            string? normalizedEmail,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.NormalizedEmail = normalizedEmail;

            return Task.CompletedTask;
        }

        // ==========================================
        // LOCKOUT STORE
        // ==========================================

        public Task<DateTimeOffset?> GetLockoutEndDateAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.LockoutEnd);
        }

        public Task SetLockoutEndDateAsync(
            ApplicationUser user,
            DateTimeOffset? lockoutEnd,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.LockoutEnd = lockoutEnd;

            return Task.CompletedTask;
        }

        public Task<int> IncrementAccessFailedCountAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.AccessFailedCount++;

            return Task.FromResult(user.AccessFailedCount);
        }

        public Task ResetAccessFailedCountAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.AccessFailedCount = 0;

            return Task.CompletedTask;
        }

        public Task<int> GetAccessFailedCountAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.AccessFailedCount);
        }

        public Task<bool> GetLockoutEnabledAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.LockoutEnabled);
        }

        public Task SetLockoutEnabledAsync(
            ApplicationUser user,
            bool enabled,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.LockoutEnabled = enabled;

            return Task.CompletedTask;
        }

        // ==========================================
        // SECURITY STAMP STORE
        // ==========================================

        public Task SetSecurityStampAsync(
            ApplicationUser user,
            string stamp,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            user.SecurityStamp = stamp;

            return Task.CompletedTask;
        }

        public Task<string?> GetSecurityStampAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(user.SecurityStamp);
        }

        // ==========================================
        // ROLE STORE
        // ==========================================

        public async Task AddToRoleAsync(
            ApplicationUser user,
            string normalizedRoleName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var role =
                await _repository
                    .QuerySingleOrDefaultAsync<IdentityRole>(
                        "dbo.usp_Identity_Role_GetByNormalizedName",
                        new
                        {
                            NormalizedName = normalizedRoleName
                        });

            if (role == null)
            {
                throw new InvalidOperationException(
                    "Role not found.");
            }

            await _repository.ExecuteAsync(
                "dbo.usp_Identity_UserRole_Add",
                new
                {
                    UserId = user.Id,
                    RoleId = role.Id
                });
        }

        public async Task RemoveFromRoleAsync(
            ApplicationUser user,
            string normalizedRoleName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var role =
                await _repository
                    .QuerySingleOrDefaultAsync<IdentityRole>(
                        "dbo.usp_Identity_Role_GetByNormalizedName",
                        new
                        {
                            NormalizedName = normalizedRoleName
                        });

            if (role == null)
            {
                return;
            }

            await _repository.ExecuteAsync(
                "dbo.usp_Identity_UserRole_Remove",
                new
                {
                    UserId = user.Id,
                    RoleId = role.Id
                });
        }

        public async Task<IList<string>> GetRolesAsync(
            ApplicationUser user,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var roles = await _repository.QueryAsync<string>(
                "dbo.usp_Identity_UserRole_GetRoles",
                new
                {
                    UserId = user.Id
                });

            return roles.ToList();
        }

        public async Task<bool> IsInRoleAsync(
            ApplicationUser user,
            string normalizedRoleName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await _repository.ExecuteScalarAsync<bool>(
                "dbo.usp_Identity_UserRole_IsInRole",
                new
                {
                    UserId = user.Id,
                    NormalizedRoleName = normalizedRoleName
                });
        }

        public async Task<IList<ApplicationUser>> GetUsersInRoleAsync(
            string normalizedRoleName,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var users = await _repository.QueryAsync<ApplicationUser>(
                "dbo.usp_Identity_UserRole_GetUsersInRole",
                new
                {
                    NormalizedRoleName = normalizedRoleName
                });

            return users.ToList();
        }

        // ==========================================
        // DISPOSE
        // ==========================================

        public void Dispose()
        {
            // Connections are opened and disposed
            // inside IdentityDbRepository operations.
        }
    }
}
