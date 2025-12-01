using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities;

namespace MINHTAM_Original.Services.Implementations
{
    public class BannerService : IBannerService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BannerService> _logger;

        public BannerService(ApplicationDbContext context, ILogger<BannerService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<BannerDTO>> GetAllBannersAsync()
        {
            return await _context.Banners
                .OrderBy(b => b.Position)
                .ThenBy(b => b.DisplayOrder)
                .Select(b => new BannerDTO
                {
                    BannerId = b.BannerId,
                    Title = b.Title,
                    Description = b.Description,
                    ImageUrl = b.ImageUrl,
                    LinkUrl = b.LinkUrl,
                    Position = Enum.Parse<Models.Enums.BannerPosition>(b.Position),
                    PositionDisplay = EnumMapper.GetDisplayName(Enum.Parse<Models.Enums.BannerPosition>(b.Position)),
                    DisplayOrder = b.DisplayOrder,
                    IsActive = b.IsActive,
                    StartDate = b.StartDate,
                    EndDate = b.EndDate,
                    CreatedDate = b.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<List<BannerDTO>> GetActiveBannersAsync(Models.Enums.BannerPosition? position = null)
        {
            var now = DateTime.Now;
            var query = _context.Banners
                .Where(b => b.IsActive && b.StartDate <= now && b.EndDate >= now);

            if (position.HasValue)
            {
                query = query.Where(b => b.Position == position.Value.ToString());
            }

            return await query
                .OrderBy(b => b.Position)
                .ThenBy(b => b.DisplayOrder)
                .Select(b => new BannerDTO
                {
                    BannerId = b.BannerId,
                    Title = b.Title,
                    Description = b.Description,
                    ImageUrl = b.ImageUrl,
                    LinkUrl = b.LinkUrl,
                    Position = Enum.Parse<Models.Enums.BannerPosition>(b.Position),
                    PositionDisplay = EnumMapper.GetDisplayName(Enum.Parse<Models.Enums.BannerPosition>(b.Position)),
                    DisplayOrder = b.DisplayOrder,
                    IsActive = b.IsActive,
                    StartDate = b.StartDate,
                    EndDate = b.EndDate,
                    CreatedDate = b.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<List<BannerDTO>> GetBannersByPositionAsync(Models.Enums.BannerPosition position)
        {
            var now = DateTime.Now;
            return await _context.Banners
                .Where(b => b.Position == position.ToString() && b.IsActive && b.StartDate <= now && b.EndDate >= now)
                .OrderBy(b => b.DisplayOrder)
                .Select(b => new BannerDTO
                {
                    BannerId = b.BannerId,
                    Title = b.Title,
                    Description = b.Description,
                    ImageUrl = b.ImageUrl,
                    LinkUrl = b.LinkUrl,
                    Position = Enum.Parse<Models.Enums.BannerPosition>(b.Position),
                    PositionDisplay = EnumMapper.GetDisplayName(Enum.Parse<Models.Enums.BannerPosition>(b.Position)),
                    DisplayOrder = b.DisplayOrder,
                    IsActive = b.IsActive,
                    StartDate = b.StartDate,
                    EndDate = b.EndDate,
                    CreatedDate = b.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<BannerDTO?> GetBannerByIdAsync(int bannerId)
        {
            return await _context.Banners
                .Where(b => b.BannerId == bannerId)
                .Select(b => new BannerDTO
                {
                    BannerId = b.BannerId,
                    Title = b.Title,
                    Description = b.Description,
                    ImageUrl = b.ImageUrl,
                    LinkUrl = b.LinkUrl,
                    Position = Enum.Parse<Models.Enums.BannerPosition>(b.Position),
                    PositionDisplay = EnumMapper.GetDisplayName(Enum.Parse<Models.Enums.BannerPosition>(b.Position)),
                    DisplayOrder = b.DisplayOrder,
                    IsActive = b.IsActive,
                    StartDate = b.StartDate,
                    EndDate = b.EndDate,
                    CreatedDate = b.CreatedDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<AdminOperationResultDTO> CreateBannerAsync(BannerRequestDTO request)
        {
            try
            {
                var banner = new Banner
                {
                    Title = request.Title,
                    Description = request.Description,
                    ImageUrl = request.ImageUrl,
                    LinkUrl = request.LinkUrl,
                    Position = request.Position.ToString(),
                    DisplayOrder = request.DisplayOrder,
                    IsActive = request.IsActive,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate ?? DateTime.MaxValue,
                    CreatedDate = DateTime.Now
                };

                _context.Banners.Add(banner);
                await _context.SaveChangesAsync();

                return new AdminOperationResultDTO
                {
                    Success = true,
                    Message = "Tạo banner thành công",
                    Data = banner.BannerId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating banner");
                return new AdminOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<AdminOperationResultDTO> UpdateBannerAsync(BannerRequestDTO request)
        {
            try
            {
                if (!request.BannerId.HasValue)
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "BannerId là bắt buộc"
                    };
                }

                var banner = await _context.Banners.FindAsync(request.BannerId.Value);
                if (banner == null)
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "Không tìm thấy banner"
                    };
                }

                banner.Title = request.Title;
                banner.Description = request.Description;
                banner.ImageUrl = request.ImageUrl;
                banner.LinkUrl = request.LinkUrl;
                banner.Position = request.Position.ToString();
                banner.DisplayOrder = request.DisplayOrder;
                banner.IsActive = request.IsActive;
                banner.StartDate = request.StartDate;
                banner.EndDate = request.EndDate ?? DateTime.MaxValue;
                banner.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return new AdminOperationResultDTO
                {
                    Success = true,
                    Message = "Cập nhật banner thành công"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating banner {BannerId}", request.BannerId);
                return new AdminOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<bool> DeleteBannerAsync(int bannerId)
        {
            try
            {
                var banner = await _context.Banners.FindAsync(bannerId);
                if (banner == null) return false;

                _context.Banners.Remove(banner);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting banner {BannerId}", bannerId);
                return false;
            }
        }

        public async Task<bool> ToggleBannerStatusAsync(int bannerId)
        {
            try
            {
                var banner = await _context.Banners.FindAsync(bannerId);
                if (banner == null) return false;

                banner.IsActive = !banner.IsActive;
                banner.UpdatedDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling banner status {BannerId}", bannerId);
                return false;
            }
        }

    }
}
