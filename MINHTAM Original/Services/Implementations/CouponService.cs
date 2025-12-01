using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities;

namespace MINHTAM_Original.Services.Implementations
{
    public class CouponService : ICouponService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CouponService> _logger;

        public CouponService(ApplicationDbContext context, ILogger<CouponService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<PagedResultDTO<CouponManagementDTO>> GetCouponsAsync(int pageNumber = 1, int pageSize = 20, bool? isActive = null)
        {
            var query = _context.Coupons.AsQueryable();

            if (isActive.HasValue)
            {
                query = query.Where(c => c.IsActive == isActive.Value);
            }

            var totalCount = await query.CountAsync();
            var coupons = await query
                .OrderByDescending(c => c.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new CouponManagementDTO
                {
                    CouponId = c.CouponId,
                    CouponCode = c.CouponCode,
                    CouponName = c.Description ?? c.CouponCode,
                    Description = c.Description,
                    DiscountType = Enum.Parse<DiscountType>(c.DiscountType), DiscountTypeDisplay = EnumMapper.GetDisplayName(Enum.Parse<DiscountType>(c.DiscountType)),
                    DiscountValue = c.DiscountValue,
                    MaxDiscountAmount = c.MaxDiscountAmount,
                    MinOrderAmount = c.MinOrderAmount,
                    UsageLimit = c.UsageLimit,
                    MaxUsage = c.UsageLimit,
                    UsedCount = c.UsedCount,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();

            return new PagedResultDTO<CouponManagementDTO>
            {
                Items = coupons,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                CurrentPage = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<List<CouponManagementDTO>> GetActiveCouponsAsync()
        {
            var now = DateTime.Now;
            return await _context.Coupons
                .Where(c => c.IsActive && c.StartDate <= now && c.EndDate >= now)
                .OrderByDescending(c => c.DiscountValue)
                .Select(c => new CouponManagementDTO
                {
                    CouponId = c.CouponId,
                    CouponCode = c.CouponCode,
                    CouponName = c.Description ?? c.CouponCode,
                    Description = c.Description,
                    DiscountType = Enum.Parse<DiscountType>(c.DiscountType), DiscountTypeDisplay = EnumMapper.GetDisplayName(Enum.Parse<DiscountType>(c.DiscountType)),
                    DiscountValue = c.DiscountValue,
                    MaxDiscountAmount = c.MaxDiscountAmount,
                    MinOrderAmount = c.MinOrderAmount,
                    UsageLimit = c.UsageLimit,
                    MaxUsage = c.UsageLimit,
                    UsedCount = c.UsedCount,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<CouponManagementDTO?> GetCouponByIdAsync(int couponId)
        {
            return await _context.Coupons
                .Where(c => c.CouponId == couponId)
                .Select(c => new CouponManagementDTO
                {
                    CouponId = c.CouponId,
                    CouponCode = c.CouponCode,
                    CouponName = c.Description ?? c.CouponCode,
                    Description = c.Description,
                    DiscountType = Enum.Parse<DiscountType>(c.DiscountType), DiscountTypeDisplay = EnumMapper.GetDisplayName(Enum.Parse<DiscountType>(c.DiscountType)),
                    DiscountValue = c.DiscountValue,
                    MaxDiscountAmount = c.MaxDiscountAmount,
                    MinOrderAmount = c.MinOrderAmount,
                    UsageLimit = c.UsageLimit,
                    MaxUsage = c.UsageLimit,
                    UsedCount = c.UsedCount,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<CouponManagementDTO?> GetCouponByCodeAsync(string couponCode)
        {
            return await _context.Coupons
                .Where(c => c.CouponCode == couponCode.ToUpper())
                .Select(c => new CouponManagementDTO
                {
                    CouponId = c.CouponId,
                    CouponCode = c.CouponCode,
                    CouponName = c.Description ?? c.CouponCode,
                    Description = c.Description,
                    DiscountType = Enum.Parse<DiscountType>(c.DiscountType), DiscountTypeDisplay = EnumMapper.GetDisplayName(Enum.Parse<DiscountType>(c.DiscountType)),
                    DiscountValue = c.DiscountValue,
                    MaxDiscountAmount = c.MaxDiscountAmount,
                    MinOrderAmount = c.MinOrderAmount,
                    UsageLimit = c.UsageLimit,
                    MaxUsage = c.UsageLimit,
                    UsedCount = c.UsedCount,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate
                })
                .FirstOrDefaultAsync();
        }

        public async Task<CouponManagementDTO> ValidateCouponAsync(string couponCode, decimal orderAmount)
        {
            var coupon = await _context.Coupons
                .FirstOrDefaultAsync(c => c.CouponCode == couponCode.ToUpper());

            var now = DateTime.Now;
            var dto = coupon == null ? new CouponManagementDTO {
                CouponId = 0,
                CouponCode = couponCode,
                DiscountType = Models.Enums.DiscountType.Percentage,
                DiscountTypeDisplay = "",
                DiscountValue = 0,
                MinOrderAmount = 0,
                StartDate = now,
                EndDate = now,
                IsActive = false,
                UsedCount = 0,
                CreatedDate = now,
                IsValid = false,
                DiscountAmount = 0,
                ErrorMessage = "Không tìm thấy mã giảm giá"
            } : MapToCouponManagementDTO(coupon);

            if (coupon == null)
                return dto;

            if (!coupon.IsActive)
            {
                dto.IsValid = false;
                dto.ErrorMessage = "Mã giảm giá đã bị vô hiệu hóa";
                return dto;
            }

            if (now < coupon.StartDate)
            {
                dto.IsValid = false;
                dto.ErrorMessage = "Mã giảm giá chưa bắt đầu";
                return dto;
            }
            if (now > coupon.EndDate)
            {
                dto.IsValid = false;
                dto.ErrorMessage = "Mã giảm giá đã hết hạn";
                return dto;
            }

            if (coupon.UsageLimit.HasValue && coupon.UsedCount >= coupon.UsageLimit.Value)
            {
                dto.IsValid = false;
                dto.ErrorMessage = "Mã giảm giá đã hết lượt sử dụng";
                return dto;
            }

            if (orderAmount < coupon.MinOrderAmount)
            {
                dto.IsValid = false;
                dto.ErrorMessage = $"Đơn hàng phải từ {coupon.MinOrderAmount:N0}đ để áp dụng mã này";
                return dto;
            }

            // Calculate discount
            decimal discount = 0;
            if (coupon.DiscountType == Models.Enums.DiscountType.Percentage.ToString())
            {
                discount = orderAmount * coupon.DiscountValue / 100m;
                if (coupon.MaxDiscountAmount.HasValue && discount > coupon.MaxDiscountAmount.Value)
                    discount = coupon.MaxDiscountAmount.Value;
            }
            else // Amount
            {
                discount = coupon.DiscountValue;
            }
            if (discount > orderAmount) discount = orderAmount;

            dto.IsValid = true;
            dto.DiscountAmount = discount;
            dto.ErrorMessage = string.Empty;
            return dto;
        }

        private CouponManagementDTO MapToCouponManagementDTO(Coupon coupon)
        {
            return new CouponManagementDTO
            {
                CouponId = coupon.CouponId,
                CouponCode = coupon.CouponCode,
                CouponName = coupon.Description ?? coupon.CouponCode,
                Description = coupon.Description,
                DiscountType = Enum.Parse<DiscountType>(coupon.DiscountType),
                DiscountTypeDisplay = EnumMapper.GetDisplayName(Enum.Parse<DiscountType>(coupon.DiscountType)),
                DiscountValue = coupon.DiscountValue,
                MaxDiscountAmount = coupon.MaxDiscountAmount,
                MinOrderAmount = coupon.MinOrderAmount,
                UsageLimit = coupon.UsageLimit,
                MaxUsage = coupon.UsageLimit,
                UsedCount = coupon.UsedCount,
                StartDate = coupon.StartDate,
                EndDate = coupon.EndDate,
                IsActive = coupon.IsActive,
                CreatedDate = coupon.CreatedDate
            };
        }

        public async Task<AdminOperationResultDTO> CreateCouponAsync(CouponRequestDTO request)
        {
            try
            {
                var coupon = new Coupon
                {
                    CouponCode = request.CouponCode.ToUpper(),
                    Description = request.Description,
                    DiscountType = request.DiscountType.ToString(),
                    DiscountValue = request.DiscountValue,
                    MaxDiscountAmount = request.MaxDiscountAmount,
                    MinOrderAmount = request.MinOrderAmount,
                    UsageLimit = request.UsageLimit,
                    UsedCount = 0,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    IsActive = request.IsActive,
                    CreatedDate = DateTime.Now
                };

                _context.Coupons.Add(coupon);
                await _context.SaveChangesAsync();

                return new AdminOperationResultDTO
                {
                    Success = true,
                    Message = "Tạo mã giảm giá thành công",
                    Data = coupon.CouponId
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating coupon");
                return new AdminOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<AdminOperationResultDTO> UpdateCouponAsync(CouponRequestDTO request)
        {
            try
            {
                if (!request.CouponId.HasValue)
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "CouponId là bắt buộc"
                    };
                }

                var coupon = await _context.Coupons.FindAsync(request.CouponId.Value);
                if (coupon == null)
                {
                    return new AdminOperationResultDTO
                    {
                        Success = false,
                        Message = "Không tìm thấy mã giảm giá"
                    };
                }

                coupon.CouponCode = request.CouponCode.ToUpper();
                coupon.Description = request.Description;
                coupon.DiscountType = request.DiscountType.ToString();
                coupon.DiscountValue = request.DiscountValue;
                coupon.MaxDiscountAmount = request.MaxDiscountAmount;
                coupon.MinOrderAmount = request.MinOrderAmount;
                coupon.UsageLimit = request.UsageLimit;
                coupon.StartDate = request.StartDate;
                coupon.EndDate = request.EndDate;
                coupon.IsActive = request.IsActive;

                await _context.SaveChangesAsync();
                return new AdminOperationResultDTO
                {
                    Success = true,
                    Message = "Cập nhật mã giảm giá thành công"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating coupon {CouponId}", request.CouponId);
                return new AdminOperationResultDTO
                {
                    Success = false,
                    Message = "Có lỗi xảy ra",
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<bool> DeleteCouponAsync(int couponId)
        {
            try
            {
                var coupon = await _context.Coupons.FindAsync(couponId);
                if (coupon == null) return false;

                // Kiểm tra đã được sử dụng chưa
                if (coupon.UsedCount > 0)
                {
                    return false; // Không cho xóa nếu đã được sử dụng
                }

                _context.Coupons.Remove(coupon);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting coupon {CouponId}", couponId);
                return false;
            }
        }

        public async Task<bool> ToggleCouponStatusAsync(int couponId)
        {
            try
            {
                var coupon = await _context.Coupons.FindAsync(couponId);
                if (coupon == null) return false;

                coupon.IsActive = !coupon.IsActive;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling coupon status {CouponId}", couponId);
                return false;
            }
        }

        public async Task<bool> UseCouponAsync(int couponId)
        {
            return await IncrementUsageAsync(couponId);
        }

        public async Task<bool> IncrementUsageAsync(int couponId)
        {
            try
            {
                var coupon = await _context.Coupons.FindAsync(couponId);
                if (coupon == null) return false;

                coupon.UsedCount++;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error incrementing coupon usage {CouponId}", couponId);
                return false;
            }
        }

        public async Task<bool> DecrementUsageAsync(int couponId)
        {
            try
            {
                var coupon = await _context.Coupons.FindAsync(couponId);
                if (coupon == null || coupon.UsedCount == 0) return false;

                coupon.UsedCount--;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error decrementing coupon usage {CouponId}", couponId);
                return false;
            }
        }

        public async Task<bool> ToggleCouponActiveAsync(int couponId)
        {
            return await ToggleCouponStatusAsync(couponId);
        }

        public async Task<List<CouponUsageDTO>> GetCouponUsageHistoryAsync(int couponId)
        {
            // Stub implementation - sẽ cần thêm bảng CouponUsageHistory nếu muốn track chi tiết
            return new List<CouponUsageDTO>();
        }

        public async Task<CouponStatisticsDTO> GetCouponStatisticsAsync(int couponId)
        {
            var coupon = await _context.Coupons.FindAsync(couponId);
            if (coupon == null)
                return new CouponStatisticsDTO { CouponCode = "Not Found" };

            return new CouponStatisticsDTO
            {
                CouponId = coupon.CouponId,
                CouponCode = coupon.CouponCode,
                TotalUsed = coupon.UsedCount,
                TotalDiscountAmount = 0, // Cần tính từ Orders
                AverageDiscountAmount = 0,
                TotalOrders = 0,
                TotalOrderValue = 0
            };
        }
    }
}
