using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;
using MINHTAM_Original.Utilities.Constants;

namespace MINHTAM_Original.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IBrandService _brandService;
        private readonly ILogger<HomeController> _logger;
        private readonly ISettingService _settingService;

        public HomeController(
            IProductService productService,
            ICategoryService categoryService,
            IBrandService brandService,
            ISettingService settingService,
            ILogger<HomeController> logger)
        {
            _productService = productService;
            _categoryService = categoryService;
            _brandService = brandService;
            _settingService = settingService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Sequentially load data to avoid concurrent DbContext operations
            ViewBag.FeaturedProducts = await _productService.GetProductsAsync(new ProductFilterDTO
            {
                IsFeatured = true,
                PageNumber = 1,
                PageSize = 8
            });

            ViewBag.NewProducts = await _productService.GetProductsAsync(new ProductFilterDTO
            {
                IsNew = true,
                PageNumber = 1,
                PageSize = 8
            });

            ViewBag.BestSellers = await _productService.GetProductsAsync(new ProductFilterDTO
            {
                IsBestSeller = true,
                PageNumber = 1,
                PageSize = 8
            });

            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            var generalSettings = await _settingService.GetValuesAsync(new[]
            {
                SettingKeys.ShopName,
                SettingKeys.ShopTagline,
                SettingKeys.SupportEmail,
                SettingKeys.SupportHotline,
                SettingKeys.SupportAddress
            });

            ViewBag.ShopName = string.IsNullOrWhiteSpace(generalSettings.GetValueOrDefault(SettingKeys.ShopName))
                ? "MINHTAM Original"
                : generalSettings[SettingKeys.ShopName];
            ViewBag.ShopTagline = generalSettings.GetValueOrDefault(SettingKeys.ShopTagline);
            ViewBag.SupportEmail = generalSettings.GetValueOrDefault(SettingKeys.SupportEmail);
            ViewBag.SupportHotline = generalSettings.GetValueOrDefault(SettingKeys.SupportHotline);
            ViewBag.SupportAddress = generalSettings.GetValueOrDefault(SettingKeys.SupportAddress);

            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
