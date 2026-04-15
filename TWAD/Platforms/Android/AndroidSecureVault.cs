using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Interfaces;

namespace TWAD.Platforms.Android
{
    public class AndroidSecureVault : ISecureVault
    {
        public Task StoreAsync(string key, string value) =>
            SecureStorage.Default.SetAsync(key, value);

        public async Task<string?> RetrieveAsync(string key)
        {
            try { return await SecureStorage.Default.GetAsync(key); }
            catch { return null; }
        }

        public Task DeleteAsync(string key)
        {
            SecureStorage.Default.Remove(key);
            return Task.CompletedTask;
        }
    }
}
