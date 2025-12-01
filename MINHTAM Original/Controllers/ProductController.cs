using Microsoft.AspNetCore.Mvc;
using MINHTAM_Original.Models.DTOs;
using MINHTAM_Original.Services.Interfaces;

namespace MINHTAM_Original.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IBrandService _brandService;
        private readonly IReviewService _reviewService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(
            IProductService productService,
            ICategoryService categoryService,
            IBrandService brandService,
            IReviewService reviewService,
            ILogger<ProductController> logger)
        {
            _productService = productService;
            _categoryService = categoryService;
            _brandService = brandService;
            _reviewService = reviewService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(ProductFilterDTO filter)
        {
            // Load categories and brands for filters
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            var products = await _productService.GetProductsAsync(filter);
            return View(products);
        }

        [HttpGet("Product/Details")]
        [HttpGet("Product/Details/{id:int}")]
        public async Task<IActionResult> Details(int? id, string? slug)
        {
            try
            {
                ProductDetailDTO? product = null;

                _logger.LogInformation("Details called with id={Id}, slug={Slug}", id, slug);

                // Prioritize slug over id
                if (!string.IsNullOrEmpty(slug))
                {
                    _logger.LogInformation("Searching product by slug: {Slug}", slug);
                    product = await _productService.GetProductBySlugAsync(slug);
                }
                else if (id.HasValue)
                {
                    _logger.LogInformation("Searching product by id: {Id}", id);
                    product = await _productService.GetProductByIdAsync(id.Value);
                }
                
                if (product == null)
                {
                    _logger.LogWarning("Product not found with id={Id}, slug={Slug}", id, slug);
                    return NotFound();
                }

                _logger.LogInformation("Product found: {ProductName} (ID: {ProductId})", product.ProductName, product.ProductId);

                // Load reviews for the product
                ViewBag.Reviews = await _reviewService.GetProductReviewsAsync(product.ProductId, 1, 10, true);

                return View(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading product details with id={Id}, slug={Slug}", id, slug);
                throw;
            }
        }

        [HttpGet]
        [Route("Product/{slug}")]
        public async Task<IActionResult> DetailsBySlug(string slug)
        {
            var product = await _productService.GetProductBySlugAsync(slug);
            
            if (product == null)
            {
                return NotFound();
            }

            // Load reviews for the product
            ViewBag.Reviews = await _reviewService.GetProductReviewsAsync(product.ProductId, 1, 10, true);

            return View("Details", product);
        }

        [HttpGet("Product/Search")]
        public async Task<IActionResult> Search(string q, int pageNumber = 1, int pageSize = 12)
        {
            if (string.IsNullOrWhiteSpace(q))
            {
                return RedirectToAction(nameof(Index));
            }

            var filter = new ProductFilterDTO
            {
                SearchKeyword = q,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            ViewBag.SearchQuery = q;
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            var products = await _productService.GetProductsAsync(filter);
            return View("Index", products);
        }

        [HttpGet]
        [Route("Category/{slug}")]
        public async Task<IActionResult> Category(string slug, ProductFilterDTO filter)
        {
            var category = await _categoryService.GetCategoryBySlugAsync(slug);
            
            if (category == null)
            {
                return NotFound();
            }

            ViewBag.Category = category;
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            filter.CategoryId = category.CategoryId;
            var products = await _productService.GetProductsAsync(filter);
            
            return View("Index", products);
        }

        [HttpGet]
        [Route("Brand/{slug}")]
        public async Task<IActionResult> Brand(string slug, ProductFilterDTO filter)
        {
            var brand = await _brandService.GetBrandBySlugAsync(slug);
            
            if (brand == null)
            {
                return NotFound();
            }

            ViewBag.Brand = brand;
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            filter.BrandId = brand.BrandId;
            var products = await _productService.GetProductsAsync(filter);
            
            return View("Index", products);
        }

        [HttpGet]
        public async Task<IActionResult> Featured(int pageNumber = 1, int pageSize = 12)
        {
            var filter = new ProductFilterDTO
            {
                IsFeatured = true,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            ViewBag.Title = "Sản Phẩm Nổi Bật";
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            var products = await _productService.GetProductsAsync(filter);
            return View("Index", products);
        }

        [HttpGet]
        public async Task<IActionResult> BestSeller(int pageNumber = 1, int pageSize = 12)
        {
            var filter = new ProductFilterDTO
            {
                IsBestSeller = true,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            ViewBag.Title = "Sản Phẩm Bán Chạy";
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            var products = await _productService.GetProductsAsync(filter);
            return View("Index", products);
        }

        [HttpGet]
        public async Task<IActionResult> NewArrivals(int pageNumber = 1, int pageSize = 12)
        {
            var filter = new ProductFilterDTO
            {
                IsNew = true,
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            ViewBag.Title = "Sản Phẩm Mới";
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            var products = await _productService.GetProductsAsync(filter);
            return View("Index", products);
        }

        [HttpGet]
        public async Task<IActionResult> Sale(int pageNumber = 1, int pageSize = 12)
        {
            var filter = new ProductFilterDTO
            {
                MinPrice = 0, // Products with sale price (will be filtered in service)
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            ViewBag.Title = "Sản Phẩm Giảm Giá";
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Brands = await _brandService.GetAllBrandsAsync();

            var products = await _productService.GetProductsAsync(filter);
            return View("Index", products);
        }
    }
}
