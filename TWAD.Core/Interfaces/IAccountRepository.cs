using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Models;

namespace TWAD.Core.Interfaces
{
    public interface IAccountRepository
    {
        Task<IReadOnlyList<AccountModel>> GetAllAsync();
        Task SaveAsync(AccountModel account);
        Task DeleteAsync(Guid id);
        Task UpdateSortOrderAsync(IEnumerable<(Guid id, int order)> updates);
    }
}
