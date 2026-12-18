using Application.Abstractions.Persistence;
using System;
using System.Collections.Generic;
using System.Text;
namespace Aplication.Abstraction.Persistance.User
{
    using Domain.Entities.User;
    public interface IUserRepository : IRepositoryBase<User>
    {
        Task<User?> GetByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<User?> GetByEmailWithSecurityAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<User?> GetByUserNameAsync(
            string userName,
            CancellationToken cancellationToken = default);

        Task<User?> GetByGoogleSubjectWithSecurityAsync(
            string googleSubject,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByEmailAsync(
            string email,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsByUserNameAsync(
            string userName,
            CancellationToken cancellationToken = default);
    }
}
