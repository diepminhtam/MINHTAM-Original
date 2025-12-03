using System;
using System.Collections.Generic;
using MINHTAM_Original.Models.DTOs;

namespace MINHTAM_Original.Models.ViewModels.Contact
{
    public class ContactHistoryViewModel
    {
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public IReadOnlyList<ContactThreadDTO> Threads { get; set; } = Array.Empty<ContactThreadDTO>();
    }
}
