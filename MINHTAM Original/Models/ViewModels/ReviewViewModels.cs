using System.ComponentModel.DataAnnotations;

namespace MINHTAM_Original.Models.ViewModels;

public class CreateReviewViewModel
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int OrderDetailId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn đánh giá sao")]
    [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao")]
    [Display(Name = "Đánh giá")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Nội dung đánh giá là bắt buộc")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Nội dung đánh giá phải từ 10 đến 1000 ký tự")]
    [Display(Name = "Nội dung đánh giá")]
    public string Comment { get; set; } = string.Empty;

    [Display(Name = "Hình ảnh đánh giá")]
    public List<IFormFile>? Images { get; set; }
}

public class EditReviewViewModel
{
    public int ReviewId { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn đánh giá sao")]
    [Range(1, 5, ErrorMessage = "Đánh giá phải từ 1 đến 5 sao")]
    [Display(Name = "Đánh giá")]
    public int Rating { get; set; }

    [Required(ErrorMessage = "Nội dung đánh giá là bắt buộc")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Nội dung đánh giá phải từ 10 đến 1000 ký tự")]
    [Display(Name = "Nội dung đánh giá")]
    public string Comment { get; set; } = string.Empty;

    public List<string>? ExistingImages { get; set; }
    
    [Display(Name = "Hình ảnh mới")]
    public List<IFormFile>? NewImages { get; set; }
    
    public List<string>? ImagesToDelete { get; set; }
}
