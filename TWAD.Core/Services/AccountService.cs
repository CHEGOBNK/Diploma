using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TWAD.Core.Interfaces;
using TWAD.Core.Models;

namespace TWAD.Core.Services
{
    public class AccountService
    {
        private readonly IAccountRepository _repo;
        private readonly ISecureVault _vault;

        public AccountService(IAccountRepository repo, ISecureVault vault)
        {
            _repo = repo;
            _vault = vault;
        }

        public Task<IReadOnlyList<AccountModel>> GetAllAsync() =>
            _repo.GetAllAsync();

        public async Task AddAsync(AccountModel account)
        {
            // Fetch all current accounts to check for duplicate secrets
            var current = await GetAllWithSecretsAsync();
            var existing = current.FirstOrDefault(a => a.Secret == account.Secret);

            Guid targetId = account.Id;

            if (existing != null)
            {
                // Update the existing ID to overwrite instead of creating new
                targetId = existing.Id;
            }

            await _vault.StoreAsync(targetId.ToString(), account.Secret);

            // Save row to DB (without secret)
            var sanitised = new AccountModel
            {
                Id = targetId,
                Issuer = account.Issuer,
                Label = account.Label,
                Secret = string.Empty,
                Algorithm = account.Algorithm,
                Digits = account.Digits,
                Period = account.Period,
                SortOrder = existing?.SortOrder ?? account.SortOrder,
                CreatedAt = existing?.CreatedAt ?? account.CreatedAt
            };

            await _repo.SaveAsync(sanitised);
        }

        public async Task RemoveAsync(Guid id)
        {
            await _vault.DeleteAsync(id.ToString());
            await _repo.DeleteAsync(id);
        }

        public Task UpdateSortOrderAsync(IEnumerable<(Guid id, int order)> updates) =>
            _repo.UpdateSortOrderAsync(updates);

        // Loads all accounts from the repo and re-attaches secrets from the vault.
        public async Task<IReadOnlyList<AccountModel>> GetAllWithSecretsAsync()
        {
            var accounts = await _repo.GetAllAsync();
            var result = new List<AccountModel>(accounts.Count);

            foreach (var account in accounts)
            {
                string? secret = await _vault.RetrieveAsync(account.Id.ToString());

                result.Add(new AccountModel
                {
                    Id = account.Id,
                    Issuer = account.Issuer,
                    Label = account.Label,
                    Secret = secret ?? string.Empty,
                    Algorithm = account.Algorithm,
                    Digits = account.Digits,
                    Period = account.Period,
                    SortOrder = account.SortOrder,
                    CreatedAt = account.CreatedAt
                });
            }

            return result;
        }
    }
}
