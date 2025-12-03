using Microsoft.EntityFrameworkCore;
using MINHTAM_Original.Data;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Entities;
using MINHTAM_Original.Models.Enums;
using MINHTAM_Original.Services.Interfaces;

namespace MINHTAM_Original.Services.Implementations
{
    public class ContactService : IContactService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ContactService> _logger;

        public ContactService(ApplicationDbContext context, ILogger<ContactService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ContactThreadDTO> CreateThreadAsync(CreateContactRequestDTO request, CancellationToken cancellationToken = default)
        {
            var now = DateTime.Now;
            var threadCode = await GenerateThreadCodeAsync(now, cancellationToken);

            var thread = new ContactThread
            {
                ThreadCode = threadCode,
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                Phone = request.Phone?.Trim(),
                Subject = request.Subject.Trim(),
                Status = ContactStatus.New,
                CustomerId = request.UserId,
                CreatedAt = now,
                LastMessageAt = now,
                LastMessageBy = ContactSenderType.Customer
            };

            var message = new ContactMessage
            {
                Message = request.Message.Trim(),
                SenderType = ContactSenderType.Customer,
                UserId = request.UserId,
                CreatedAt = now
            };

            thread.Messages.Add(message);

            _context.ContactThreads.Add(thread);
            await _context.SaveChangesAsync(cancellationToken);

            return MapThreadToDto(thread);
        }

        public async Task<ContactThreadDetailDTO?> GetThreadDetailAsync(int threadId, CancellationToken cancellationToken = default)
        {
            var thread = await _context.ContactThreads
                .AsNoTracking()
                .Include(ct => ct.Messages)
                .FirstOrDefaultAsync(ct => ct.ContactThreadId == threadId, cancellationToken);

            if (thread == null)
            {
                return null;
            }

            return MapDetail(thread);
        }

        public async Task<ContactThreadDetailDTO?> GetThreadDetailByCodeAsync(string threadCode, string email, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(threadCode) || string.IsNullOrWhiteSpace(email))
            {
                return null;
            }

            var normalizedCode = threadCode.Trim();
            var normalizedEmail = email.Trim();

            var thread = await _context.ContactThreads
                .AsNoTracking()
                .Include(ct => ct.Messages)
                .FirstOrDefaultAsync(ct => ct.ThreadCode == normalizedCode && ct.Email == normalizedEmail, cancellationToken);

            return thread == null ? null : MapDetail(thread);
        }

        public async Task<PagedResultDTO<ContactThreadDTO>> GetThreadsAsync(ContactThreadFilterDTO filter, CancellationToken cancellationToken = default)
        {
            var query = _context.ContactThreads.AsNoTracking();

            var pageNumber = filter.PageNumber <= 0 ? 1 : filter.PageNumber;
            var pageSize = filter.PageSize <= 0 ? 20 : filter.PageSize;

            if (!string.IsNullOrWhiteSpace(filter.Keyword))
            {
                var keyword = filter.Keyword.Trim();
                query = query.Where(ct =>
                    ct.FullName.Contains(keyword) ||
                    ct.Email.Contains(keyword) ||
                    (ct.Phone != null && ct.Phone.Contains(keyword)) ||
                    ct.Subject.Contains(keyword) ||
                    ct.ThreadCode.Contains(keyword));
            }

            if (filter.Status.HasValue)
            {
                query = query.Where(ct => ct.Status == filter.Status.Value);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query
                .OrderByDescending(ct => ct.LastMessageAt ?? ct.CreatedAt)
                .ThenByDescending(ct => ct.ContactThreadId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(ct => new ContactThreadDTO
                {
                    ContactThreadId = ct.ContactThreadId,
                    ThreadCode = ct.ThreadCode,
                    FullName = ct.FullName,
                    Email = ct.Email,
                    Phone = ct.Phone,
                    Subject = ct.Subject,
                    Status = ct.Status,
                    CreatedAt = ct.CreatedAt,
                    UpdatedAt = ct.UpdatedAt,
                    LastMessageAt = ct.LastMessageAt,
                    LastMessageBy = ct.LastMessageBy,
                    CustomerId = ct.CustomerId,
                    LatestMessageSnippet = ct.Messages
                        .OrderByDescending(m => m.CreatedAt)
                        .ThenByDescending(m => m.ContactMessageId)
                        .Select(m => m.Message)
                        .FirstOrDefault() ?? string.Empty,
                    UnreadAdminMessages = ct.Messages.Count(m => m.SenderType == ContactSenderType.Customer && !m.IsRead),
                    UnreadCustomerMessages = ct.Messages.Count(m => m.SenderType == ContactSenderType.Admin && !m.IsRead)
                })
                .ToListAsync(cancellationToken);

            return new PagedResultDTO<ContactThreadDTO>
            {
                Items = items,
                CurrentPage = pageNumber,
                PageSize = pageSize,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        public async Task<IReadOnlyList<ContactThreadDTO>> GetThreadsForUserAsync(string? email, int? userId, CancellationToken cancellationToken = default)
        {
            if (!userId.HasValue && string.IsNullOrWhiteSpace(email))
            {
                return Array.Empty<ContactThreadDTO>();
            }

            var query = _context.ContactThreads
                .AsNoTracking()
                .Include(ct => ct.Messages)
                .AsQueryable();

            if (userId.HasValue)
            {
                query = query.Where(ct => ct.CustomerId == userId.Value);
            }
            else if (!string.IsNullOrWhiteSpace(email))
            {
                var normalizedEmail = email.Trim();
                query = query.Where(ct => ct.Email == normalizedEmail);
            }

            var threads = await query
                .OrderByDescending(ct => ct.LastMessageAt ?? ct.CreatedAt)
                .ThenByDescending(ct => ct.ContactThreadId)
                .ToListAsync(cancellationToken);

            return threads.Select(MapThreadToDto).ToList();
        }

        public async Task<IReadOnlyList<ContactMessageDTO>> GetMessagesAsync(int threadId, CancellationToken cancellationToken = default)
        {
            return await _context.ContactMessages
                .AsNoTracking()
                .Where(m => m.ContactThreadId == threadId)
                .OrderBy(m => m.CreatedAt)
                .ThenBy(m => m.ContactMessageId)
                .Select(m => new ContactMessageDTO
                {
                    ContactMessageId = m.ContactMessageId,
                    ContactThreadId = m.ContactThreadId,
                    Message = m.Message,
                    SenderType = m.SenderType,
                    IsRead = m.IsRead,
                    CreatedAt = m.CreatedAt,
                    ReadAt = m.ReadAt,
                    UserId = m.UserId,
                    SenderName = m.User != null ? m.User.FullName : null
                })
                .ToListAsync(cancellationToken);
        }

        public async Task<ContactMessageDTO?> AddMessageAsync(ContactMessageRequestDTO request, CancellationToken cancellationToken = default)
        {
            var thread = await _context.ContactThreads
                .FirstOrDefaultAsync(ct => ct.ContactThreadId == request.ContactThreadId, cancellationToken);

            if (thread == null)
            {
                return null;
            }

            var now = DateTime.Now;
            var message = new ContactMessage
            {
                ContactThreadId = thread.ContactThreadId,
                Message = request.Message.Trim(),
                SenderType = request.SenderType,
                UserId = request.UserId,
                CreatedAt = now
            };

            _context.ContactMessages.Add(message);

            thread.LastMessageAt = now;
            thread.LastMessageBy = request.SenderType;
            thread.UpdatedAt = now;

            if (request.SenderType == ContactSenderType.Admin)
            {
                thread.Status = ContactStatus.Responded;
            }
            else if (thread.Status == ContactStatus.Responded)
            {
                thread.Status = ContactStatus.InProgress;
            }

            await _context.SaveChangesAsync(cancellationToken);

            return MapMessageToDto(message);
        }

        public async Task<bool> UpdateStatusAsync(int threadId, ContactStatus status, int? changedByUserId, CancellationToken cancellationToken = default)
        {
            var thread = await _context.ContactThreads.FirstOrDefaultAsync(ct => ct.ContactThreadId == threadId, cancellationToken);
            if (thread == null)
            {
                return false;
            }

            thread.Status = status;
            thread.UpdatedAt = DateTime.Now;
            if (status == ContactStatus.Closed)
            {
                thread.ResolvedAt = DateTime.Now;
            }

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update contact thread status {ThreadId}", threadId);
                return false;
            }
        }

        public async Task<bool> MarkMessagesAsReadAsync(int threadId, ContactSenderType readerType, CancellationToken cancellationToken = default)
        {
            var messages = await _context.ContactMessages
                .Where(m => m.ContactThreadId == threadId && m.SenderType != readerType && !m.IsRead)
                .ToListAsync(cancellationToken);

            if (!messages.Any())
            {
                return true;
            }

            var now = DateTime.Now;
            foreach (var message in messages)
            {
                message.IsRead = true;
                message.ReadAt = now;
            }

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static ContactThreadDTO MapThreadToDto(ContactThread thread)
        {
            var latestMessage = thread.Messages
                .OrderByDescending(m => m.CreatedAt)
                .ThenByDescending(m => m.ContactMessageId)
                .FirstOrDefault();

            return new ContactThreadDTO
            {
                ContactThreadId = thread.ContactThreadId,
                ThreadCode = thread.ThreadCode,
                FullName = thread.FullName,
                Email = thread.Email,
                Phone = thread.Phone,
                Subject = thread.Subject,
                Status = thread.Status,
                CreatedAt = thread.CreatedAt,
                UpdatedAt = thread.UpdatedAt,
                LastMessageAt = thread.LastMessageAt,
                LastMessageBy = thread.LastMessageBy,
                CustomerId = thread.CustomerId,
                LatestMessageSnippet = latestMessage?.Message,
                UnreadAdminMessages = thread.Messages.Count(m => m.SenderType == ContactSenderType.Customer && !m.IsRead),
                UnreadCustomerMessages = thread.Messages.Count(m => m.SenderType == ContactSenderType.Admin && !m.IsRead)
            };
        }

        private static ContactMessageDTO MapMessageToDto(ContactMessage message)
        {
            return new ContactMessageDTO
            {
                ContactMessageId = message.ContactMessageId,
                ContactThreadId = message.ContactThreadId,
                Message = message.Message,
                SenderType = message.SenderType,
                IsRead = message.IsRead,
                CreatedAt = message.CreatedAt,
                ReadAt = message.ReadAt,
                UserId = message.UserId,
                SenderName = message.User?.FullName
            };
        }

        private static ContactThreadDetailDTO MapDetail(ContactThread thread)
        {
            return new ContactThreadDetailDTO
            {
                Thread = MapThreadToDto(thread),
                Messages = thread.Messages
                    .OrderBy(m => m.CreatedAt)
                    .ThenBy(m => m.ContactMessageId)
                    .Select(MapMessageToDto)
                    .ToList()
            };
        }

        private async Task<string> GenerateThreadCodeAsync(DateTime now, CancellationToken cancellationToken)
        {
            var prefix = $"CT{now:yyyyMMdd}";
            var countToday = await _context.ContactThreads
                .AsNoTracking()
                .CountAsync(ct => ct.ThreadCode.StartsWith(prefix), cancellationToken);

            return $"{prefix}-{countToday + 1:0000}";
        }
    }
}
