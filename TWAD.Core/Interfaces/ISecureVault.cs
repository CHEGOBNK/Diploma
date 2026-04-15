using System;
using System.Collections.Generic;
using System.Text;

namespace TWAD.Core.Interfaces
{
    public interface ISecureVault
    {
        Task StoreAsync(string key, string value);
        Task<string?> RetrieveAsync(string key);
        Task DeleteAsync(string key);
    }
}
