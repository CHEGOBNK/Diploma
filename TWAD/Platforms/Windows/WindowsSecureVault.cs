using System;
using System.Collections.Generic;
using System.Text;
using TWAD.Core.Interfaces;
using Windows.Security.Credentials;

namespace TWAD.Platforms.Windows
{
    public class WindowsSecureVault : ISecureVault
    {
        private const string Resource = "TWAD";
        private readonly PasswordVault _vault = new();

        public Task StoreAsync(string key, string value)
        {
            try { _vault.Remove(_vault.Retrieve(Resource, key)); }
            catch { }

            _vault.Add(new PasswordCredential(Resource, key, value));
            return Task.CompletedTask;
        }

        public Task<string?> RetrieveAsync(string key)
        {
            try
            {
                var cred = _vault.Retrieve(Resource, key);
                cred.RetrievePassword();
                return Task.FromResult<string?>(cred.Password);
            }
            catch { return Task.FromResult<string?>(null); }
        }

        public Task DeleteAsync(string key)
        {
            try { _vault.Remove(_vault.Retrieve(Resource, key)); }
            catch { }
            return Task.CompletedTask;
        }
    }
}
