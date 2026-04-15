using SQLite;
using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Interfaces;
using TWAD.Core.Models;

namespace TWAD.Data
{
    public class SqliteRepository : IAccountRepository
    {
        private readonly SQLiteAsyncConnection _db;
        private bool _initialised;

        public SqliteRepository()
        {
            string dbPath = Path.Combine(
                FileSystem.AppDataDirectory, "twad.db3");

            _db = new SQLiteAsyncConnection(dbPath,
                SQLiteOpenFlags.ReadWrite |
                SQLiteOpenFlags.Create |
                SQLiteOpenFlags.FullMutex);
        }

        private async Task InitAsync()
        {
            if (_initialised) return;
            await _db.CreateTableAsync<AccountEntity>();
            _initialised = true;
        }

        public async Task<IReadOnlyList<AccountModel>> GetAllAsync()
        {
            await InitAsync();
            var rows = await _db.Table<AccountEntity>()
                                .OrderBy(e => e.SortOrder)
                                .ToListAsync();
            return rows.Select(e => e.ToModel()).ToList();
        }

        public async Task SaveAsync(AccountModel account)
        {
            await InitAsync();
            var entity = AccountEntity.FromModel(account);
            await _db.InsertOrReplaceAsync(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            await InitAsync();
            await _db.DeleteAsync<AccountEntity>(id.ToString());
        }

        public async Task UpdateSortOrderAsync(IEnumerable<(Guid id, int order)> updates)
        {
            await InitAsync();
            await _db.RunInTransactionAsync(conn =>
            {
                foreach (var (id, order) in updates)
                {
                    conn.Execute(
                        "UPDATE accounts SET SortOrder = ? WHERE Id = ?",
                        order, id.ToString());
                }
            });
        }
    }
}
