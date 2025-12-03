using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Models.Enums;

namespace MINHTAM_Original.Services.Interfaces
{
    public interface IContactService
    {
        Task<ContactThreadDTO> CreateThreadAsync(CreateContactRequestDTO request, CancellationToken cancellationToken = default);
        Task<ContactThreadDetailDTO?> GetThreadDetailAsync(int threadId, CancellationToken cancellationToken = default);
        Task<ContactThreadDetailDTO?> GetThreadDetailByCodeAsync(string threadCode, string email, CancellationToken cancellationToken = default);
        Task<PagedResultDTO<ContactThreadDTO>> GetThreadsAsync(ContactThreadFilterDTO filter, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ContactThreadDTO>> GetThreadsForUserAsync(string? email, int? userId, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<ContactMessageDTO>> GetMessagesAsync(int threadId, CancellationToken cancellationToken = default);
        Task<ContactMessageDTO?> AddMessageAsync(ContactMessageRequestDTO request, CancellationToken cancellationToken = default);
        Task<bool> UpdateStatusAsync(int threadId, ContactStatus status, int? changedByUserId, CancellationToken cancellationToken = default);
        Task<bool> MarkMessagesAsReadAsync(int threadId, ContactSenderType readerType, CancellationToken cancellationToken = default);
    }
}
