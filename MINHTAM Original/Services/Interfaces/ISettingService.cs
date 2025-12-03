using System.Collections.Generic;
using System.Threading.Tasks;

namespace MINHTAM_Original.Services.Interfaces
{
    public interface ISettingService
    {
        Task<string?> GetValueAsync(string key);
        Task<Dictionary<string, string>> GetValuesAsync(IEnumerable<string> keys);
        Task<bool> UpsertAsync(string key, string value, string? description = null);
        Task<bool> UpsertAsync(Dictionary<string, string> settings, string? description = null);
    }
}
