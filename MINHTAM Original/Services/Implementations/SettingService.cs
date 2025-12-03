using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Services.Interfaces;

namespace MINHTAM_Original.Services.Implementations
{
    public class SettingService : ISettingService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SettingService> _logger;

        public SettingService(ApplicationDbContext context, ILogger<SettingService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<string?> GetValueAsync(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return null;

            var normalizedKey = key.Trim();
            var value = await _context.Settings
                .AsNoTracking()
                .Where(s => s.SettingKey == normalizedKey)
                .Select(s => s.SettingValue)
                .FirstOrDefaultAsync();

            return value;
        }

        public async Task<Dictionary<string, string>> GetValuesAsync(IEnumerable<string> keys)
        {
            var distinctKeys = keys?
                .Where(key => !string.IsNullOrWhiteSpace(key))
                .Select(key => key.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList() ?? new List<string>();

            if (!distinctKeys.Any())
            {
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }

            var records = await _context.Settings
                .AsNoTracking()
                .Where(s => distinctKeys.Contains(s.SettingKey))
                .ToListAsync();

            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var key in distinctKeys)
            {
                var match = records.FirstOrDefault(r => r.SettingKey.Equals(key, StringComparison.OrdinalIgnoreCase));
                result[key] = match?.SettingValue ?? string.Empty;
            }

            return result;
        }

        public async Task<bool> UpsertAsync(string key, string value, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(key)) return false;

            try
            {
                var normalizedKey = key.Trim();
                var normalizedValue = value?.Trim() ?? string.Empty;

                var existingSetting = await _context.Settings.FirstOrDefaultAsync(s => s.SettingKey == normalizedKey);
                if (existingSetting == null)
                {
                    var setting = new Setting
                    {
                        SettingKey = normalizedKey,
                        SettingValue = normalizedValue,
                        Description = description,
                        UpdatedDate = DateTime.Now
                    };

                    _context.Settings.Add(setting);
                }
                else
                {
                    existingSetting.SettingValue = normalizedValue;
                    if (!string.IsNullOrWhiteSpace(description))
                    {
                        existingSetting.Description = description;
                    }
                    existingSetting.UpdatedDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting setting {SettingKey}", key);
                return false;
            }
        }

        public async Task<bool> UpsertAsync(Dictionary<string, string> settings, string? description = null)
        {
            if (settings == null || !settings.Any()) return false;

            try
            {
                var normalizedKeys = settings
                    .Where(pair => !string.IsNullOrWhiteSpace(pair.Key))
                    .ToDictionary(
                        pair => pair.Key.Trim(),
                        pair => pair.Value?.Trim() ?? string.Empty,
                        StringComparer.OrdinalIgnoreCase);

                if (!normalizedKeys.Any()) return false;

                var existingSettings = await _context.Settings
                    .Where(s => normalizedKeys.Keys.Contains(s.SettingKey))
                    .ToListAsync();

                foreach (var kvp in normalizedKeys)
                {
                    var existing = existingSettings
                        .FirstOrDefault(s => s.SettingKey.Equals(kvp.Key, StringComparison.OrdinalIgnoreCase));

                    if (existing == null)
                    {
                        _context.Settings.Add(new Setting
                        {
                            SettingKey = kvp.Key,
                            SettingValue = kvp.Value,
                            Description = description,
                            UpdatedDate = DateTime.Now
                        });
                    }
                    else
                    {
                        existing.SettingValue = kvp.Value;
                        if (!string.IsNullOrWhiteSpace(description))
                        {
                            existing.Description = description;
                        }
                        existing.UpdatedDate = DateTime.Now;
                    }
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk upserting settings");
                return false;
            }
        }
    }
}
