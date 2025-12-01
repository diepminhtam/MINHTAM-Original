using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;

namespace MINHTAM_Original.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IBrandService _brandService;
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            IProductService productService,
            ICategoryService categoryService,
            IBrandService brandService,
            ILogger<HomeController> logger)
        {
            _productService = productService;
            _categoryService = categoryService;
            _brandService = brandService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Tạm thời disable load products để tránh timeout
            // TODO: Cần optimize query hoặc thêm index vào database
            
            /*
            // Load featured products
            var featuredFilter = new ProductFilterDTO
            {
                IsFeatured = true,
                PageSize = 8
            };
            ViewBag.FeaturedProducts = await _productService.GetProductsAsync(featuredFilter);

            // Load new arrivals
            var newFilter = new ProductFilterDTO
            {
                IsNew = true,
                PageSize = 8
            };
            ViewBag.NewProducts = await _productService.GetProductsAsync(newFilter);

            // Load best sellers
            var bestSellerFilter = new ProductFilterDTO
            {
                IsBestSeller = true,
                PageSize = 8
            };
            ViewBag.BestSellers = await _productService.GetProductsAsync(bestSellerFilter);
            */

            // Load categories
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();

            // Load brands (temporarily commented out)
            // ViewBag.Brands = await _brandService.GetAllBrandsAsync();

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
