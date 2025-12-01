# Testing Guidelines - MINHTAM Original Fashion Store

Tài liệu này mô tả các phương pháp và quy trình testing cho hệ thống bán quần áo thời trang.

---

## Mục lục

1. [Tổng quan về Testing](#1-tổng-quan-về-testing)
2. [Unit Testing](#2-unit-testing)
3. [Integration Testing](#3-integration-testing)
4. [E2E Testing](#4-e2e-testing)
5. [Performance Testing](#5-performance-testing)
6. [Security Testing](#6-security-testing)
7. [Test Data Management](#7-test-data-management)
8. [CI/CD Integration](#8-cicd-integration)

---

## 1. Tổng quan về Testing

### 1.1. Testing Pyramid

```
        /\
       /  \
      / E2E \          10% - E2E Tests (Selenium, Playwright)
     /______\
    /        \
   /   Integ  \        30% - Integration Tests (WebApplicationFactory)
  /____________\
 /              \
/  Unit  Tests  \     60% - Unit Tests (xUnit, NUnit)
/________________\
```

### 1.2. Testing Frameworks

#### Unit & Integration Testing

```xml
<PackageReference Include="xUnit" Version="2.6.0" />
<PackageReference Include="xUnit.runner.visualstudio" Version="2.5.3" />
<PackageReference Include="Moq" Version="4.20.69" />
<PackageReference Include="FluentAssertions" Version="6.12.0" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="8.0.0" />
```

#### E2E Testing

```xml
<PackageReference Include="Selenium.WebDriver" Version="4.15.0" />
<PackageReference Include="Selenium.Support" Version="4.15.0" />
```

### 1.3. Test Project Structure

```
Tests/
├── MINHTAM.UnitTests/
│   ├── Services/
│   │   ├── AccountServiceTests.cs
│   │   ├── ProductServiceTests.cs
│   │   ├── CartServiceTests.cs
│   │   └── OrderServiceTests.cs
│   ├── Controllers/
│   │   ├── ProductsControllerTests.cs
│   │   └── AccountControllerTests.cs
│   └── Utilities/
│       ├── EnumMapperTests.cs
│       └── PasswordHelperTests.cs
│
├── MINHTAM.IntegrationTests/
│   ├── API/
│   │   ├── ProductAPITests.cs
│   │   ├── CartAPITests.cs
│   │   └── OrderAPITests.cs
│   ├── Workflows/
│   │   ├── CheckoutWorkflowTests.cs
│   │   └── OrderManagementWorkflowTests.cs
│   └── Database/
│       └── RepositoryTests.cs
│
└── MINHTAM.E2ETests/
    ├── Pages/
    │   ├── HomePage.cs
    │   ├── ProductPage.cs
    │   └── CheckoutPage.cs
    ├── Scenarios/
    │   ├── UserRegistrationTests.cs
    │   ├── ProductPurchaseTests.cs
    │   └── AdminOrderManagementTests.cs
    └── Helpers/
        └── TestDataHelper.cs
```

---

## 2. Unit Testing

### 2.1. Service Layer Tests

#### AccountService Tests

```csharp
using Xunit;
using Moq;
using FluentAssertions;
using MINHTAM.Services.Implementations;
using MINHTAM.Services.Interfaces;
using MINHTAM.Data;
using MINHTAM.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace MINHTAM.UnitTests.Services
{
    public class AccountServiceTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly Mock<IEmailService> _mockEmailService;
        private readonly IAccountService _accountService;

        public AccountServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase")
                .Options;

            _mockContext = new Mock<ApplicationDbContext>(options);
            _mockEmailService = new Mock<IEmailService>();
            _accountService = new AccountService(_mockContext.Object, _mockEmailService.Object);
        }

        [Fact]
        public async Task RegisterAsync_WithValidData_ShouldCreateUser()
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = "test@example.com",
                Password = "Password123!",
                FullName = "Test User",
                Phone = "0901234567"
            };

            // Act
            var result = await _accountService.RegisterAsync(registerDto);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(registerDto.Email);
            result.FullName.Should().Be(registerDto.FullName);
            result.IsActive.Should().BeTrue();
            result.EmailVerified.Should().BeFalse();
            result.LoyaltyPoints.Should().Be(0);

            _mockEmailService.Verify(
                x => x.SendWelcomeEmailAsync(It.IsAny<string>(), It.IsAny<string>()),
                Times.Once
            );
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid-email")]
        [InlineData("test@")]
        public async Task RegisterAsync_WithInvalidEmail_ShouldThrowException(string email)
        {
            // Arrange
            var registerDto = new RegisterDto
            {
                Email = email,
                Password = "Password123!",
                FullName = "Test User"
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                async () => await _accountService.RegisterAsync(registerDto)
            );
        }

        [Fact]
        public async Task RegisterAsync_WithDuplicateEmail_ShouldThrowException()
        {
            // Arrange
            var existingUser = new User
            {
                Email = "existing@example.com",
                PasswordHash = "hashedpassword"
            };

            _mockContext.Setup(x => x.Users.AnyAsync(
                u => u.Email == existingUser.Email,
                default
            )).ReturnsAsync(true);

            var registerDto = new RegisterDto
            {
                Email = "existing@example.com",
                Password = "Password123!",
                FullName = "Test User"
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _accountService.RegisterAsync(registerDto)
            );
        }

        [Fact]
        public async Task LoginAsync_WithValidCredentials_ShouldReturnUser()
        {
            // Arrange
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");
            var user = new User
            {
                UserId = 1,
                Email = "test@example.com",
                PasswordHash = passwordHash,
                FullName = "Test User",
                IsActive = true
            };

            _mockContext.Setup(x => x.Users.FirstOrDefaultAsync(
                u => u.Email == user.Email,
                default
            )).ReturnsAsync(user);

            var loginDto = new LoginDto
            {
                Email = "test@example.com",
                Password = "Password123!"
            };

            // Act
            var result = await _accountService.LoginAsync(loginDto);

            // Assert
            result.Should().NotBeNull();
            result.Email.Should().Be(user.Email);
            result.UserId.Should().Be(user.UserId);
        }

        [Fact]
        public async Task LoginAsync_WithInvalidPassword_ShouldThrowException()
        {
            // Arrange
            var passwordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPassword");
            var user = new User
            {
                Email = "test@example.com",
                PasswordHash = passwordHash,
                IsActive = true
            };

            _mockContext.Setup(x => x.Users.FirstOrDefaultAsync(
                u => u.Email == user.Email,
                default
            )).ReturnsAsync(user);

            var loginDto = new LoginDto
            {
                Email = "test@example.com",
                Password = "WrongPassword"
            };

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _accountService.LoginAsync(loginDto)
            );
        }

        [Fact]
        public async Task LoginAsync_WithInactiveUser_ShouldThrowException()
        {
            // Arrange
            var user = new User
            {
                Email = "test@example.com",
                PasswordHash = "hashedpassword",
                IsActive = false
            };

            _mockContext.Setup(x => x.Users.FirstOrDefaultAsync(
                u => u.Email == user.Email,
                default
            )).ReturnsAsync(user);

            var loginDto = new LoginDto
            {
                Email = "test@example.com",
                Password = "Password123!"
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                async () => await _accountService.LoginAsync(loginDto)
            );
        }
    }
}
```

#### ProductService Tests

```csharp
public class ProductServiceTests
{
    private readonly Mock<ApplicationDbContext> _mockContext;
    private readonly Mock<IFileService> _mockFileService;
    private readonly IProductService _productService;

    public ProductServiceTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _mockContext = new Mock<ApplicationDbContext>(options);
        _mockFileService = new Mock<IFileService>();
        _productService = new ProductService(_mockContext.Object, _mockFileService.Object);
    }

    [Fact]
    public async Task GetProductByIdAsync_WithValidId_ShouldReturnProduct()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Test Product",
            Slug = "test-product",
            BasePrice = 100000,
            IsActive = true
        };

        _mockContext.Setup(x => x.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.ProductImages)
            .Include(p => p.ProductVariants)
            .FirstOrDefaultAsync(p => p.ProductId == 1, default)
        ).ReturnsAsync(product);

        // Act
        var result = await _productService.GetProductByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.ProductId.Should().Be(1);
        result.ProductName.Should().Be("Test Product");
    }

    [Fact]
    public async Task CreateProductAsync_WithValidData_ShouldCreateProduct()
    {
        // Arrange
        var createDto = new CreateProductDto
        {
            ProductName = "New Product",
            CategoryId = 1,
            BasePrice = 200000,
            Description = "Test description"
        };

        // Act
        var result = await _productService.CreateProductAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.ProductName.Should().Be(createDto.ProductName);
        result.Slug.Should().NotBeNullOrEmpty();
        _mockContext.Verify(x => x.SaveChangesAsync(default), Times.Once);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public async Task CreateProductAsync_WithInvalidPrice_ShouldThrowException(decimal price)
    {
        // Arrange
        var createDto = new CreateProductDto
        {
            ProductName = "Product",
            BasePrice = price
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(
            async () => await _productService.CreateProductAsync(createDto)
        );
    }
}
```

#### CartService Tests

```csharp
public class CartServiceTests
{
    [Fact]
    public async Task AddToCartAsync_WithValidItem_ShouldAddItemToCart()
    {
        // Arrange
        var userId = 1;
        var addDto = new AddToCartDto
        {
            ProductId = 10,
            VariantId = 15,
            Quantity = 2
        };

        var product = new Product
        {
            ProductId = 10,
            BasePrice = 100000,
            IsActive = true
        };

        var variant = new ProductVariant
        {
            VariantId = 15,
            ProductId = 10,
            Stock = 50,
            AdditionalPrice = 10000,
            IsActive = true
        };

        _mockContext.Setup(x => x.Products.FindAsync(10))
            .ReturnsAsync(product);

        _mockContext.Setup(x => x.ProductVariants.FindAsync(15))
            .ReturnsAsync(variant);

        // Act
        var result = await _cartService.AddToCartAsync(userId, addDto);

        // Assert
        result.Should().NotBeNull();
        result.Quantity.Should().Be(2);
        result.Price.Should().Be(110000); // BasePrice + AdditionalPrice
    }

    [Fact]
    public async Task AddToCartAsync_WithInsufficientStock_ShouldThrowException()
    {
        // Arrange
        var userId = 1;
        var addDto = new AddToCartDto
        {
            ProductId = 10,
            VariantId = 15,
            Quantity = 100
        };

        var variant = new ProductVariant
        {
            VariantId = 15,
            Stock = 10
        };

        _mockContext.Setup(x => x.ProductVariants.FindAsync(15))
            .ReturnsAsync(variant);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            async () => await _cartService.AddToCartAsync(userId, addDto)
        );
    }
}
```

#### OrderService Tests

```csharp
public class OrderServiceTests
{
    [Fact]
    public async Task CreateOrderAsync_WithValidData_ShouldCreateOrder()
    {
        // Arrange
        var userId = 1;
        var createDto = new CreateOrderDto
        {
            AddressId = 5,
            PaymentMethod = PaymentMethod.COD,
            CustomerNote = "Test note"
        };

        var cart = new ShoppingCart
        {
            CartId = 1,
            UserId = userId,
            CartItems = new List<CartItem>
            {
                new CartItem
                {
                    ProductId = 10,
                    VariantId = 15,
                    Quantity = 2,
                    Price = 100000
                }
            }
        };

        var address = new Address
        {
            AddressId = 5,
            UserId = userId,
            RecipientName = "Test User",
            Phone = "0901234567",
            AddressLine = "123 Test St",
            City = "Test City"
        };

        _mockContext.Setup(x => x.ShoppingCarts
            .Include(c => c.CartItems)
            .FirstOrDefaultAsync(c => c.UserId == userId, default)
        ).ReturnsAsync(cart);

        _mockContext.Setup(x => x.Addresses.FindAsync(5))
            .ReturnsAsync(address);

        // Act
        var result = await _orderService.CreateOrderAsync(userId, createDto);

        // Assert
        result.Should().NotBeNull();
        result.OrderCode.Should().StartWith("ORD");
        result.Status.Should().Be(OrderStatus.Pending);
        result.TotalAmount.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CalculateOrderTotals_ShouldCalculateCorrectly()
    {
        // Arrange
        var cartItems = new List<CartItem>
        {
            new CartItem { Price = 100000, Quantity = 2 },
            new CartItem { Price = 150000, Quantity = 1 }
        };

        // Act
        var subtotal = cartItems.Sum(i => i.Price * i.Quantity);
        var shippingFee = subtotal >= 500000 ? 0 : 30000;
        var total = subtotal + shippingFee;

        // Assert
        subtotal.Should().Be(350000);
        shippingFee.Should().Be(30000);
        total.Should().Be(380000);
    }
}
```

### 2.2. Utility Tests

#### PasswordHelper Tests

```csharp
public class PasswordHelperTests
{
    [Fact]
    public void HashPassword_ShouldReturnHashedPassword()
    {
        // Arrange
        var password = "Password123!";

        // Act
        var hash = PasswordHelper.HashPassword(password);

        // Assert
        hash.Should().NotBeNullOrEmpty();
        hash.Should().NotBe(password);
    }

    [Fact]
    public void VerifyPassword_WithCorrectPassword_ShouldReturnTrue()
    {
        // Arrange
        var password = "Password123!";
        var hash = PasswordHelper.HashPassword(password);

        // Act
        var result = PasswordHelper.VerifyPassword(password, hash);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_WithIncorrectPassword_ShouldReturnFalse()
    {
        // Arrange
        var password = "Password123!";
        var wrongPassword = "WrongPassword";
        var hash = PasswordHelper.HashPassword(password);

        // Act
        var result = PasswordHelper.VerifyPassword(wrongPassword, hash);

        // Assert
        result.Should().BeFalse();
    }
}
```

#### EnumMapper Tests

```csharp
public class EnumMapperTests
{
    [Fact]
    public void GetDisplayName_WithValidEnum_ShouldReturnDisplayName()
    {
        // Arrange
        var status = OrderStatus.Pending;

        // Act
        var displayName = EnumMapper.GetDisplayName(status);

        // Assert
        displayName.Should().Be("Chờ xác nhận");
    }

    [Fact]
    public void GetAllValues_ShouldReturnAllEnumValues()
    {
        // Act
        var values = EnumMapper.GetAllValues<OrderStatus>();

        // Assert
        values.Should().HaveCount(6); // Pending, Confirmed, Processing, Shipping, Delivered, Cancelled
    }
}
```

---

## 3. Integration Testing

### 3.1. Setup Integration Tests

```csharp
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

public class CustomWebApplicationFactory<TProgram> : WebApplicationFactory<TProgram>
    where TProgram : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove the app's ApplicationDbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add ApplicationDbContext using in-memory database for testing
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase("InMemoryTestDb");
            });

            // Build the service provider
            var sp = services.BuildServiceProvider();

            // Create a scope to obtain a reference to the database context
            using (var scope = sp.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var db = scopedServices.GetRequiredService<ApplicationDbContext>();

                // Ensure the database is created
                db.Database.EnsureCreated();

                // Seed test data
                SeedTestData(db);
            }
        });
    }

    private void SeedTestData(ApplicationDbContext context)
    {
        // Seed roles
        context.Roles.AddRange(
            new Role { RoleId = 1, RoleName = "Admin" },
            new Role { RoleId = 2, RoleName = "Staff" },
            new Role { RoleId = 3, RoleName = "Customer" }
        );

        // Seed test user
        context.Users.Add(new User
        {
            UserId = 1,
            Email = "test@example.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            FullName = "Test User",
            RoleId = 3,
            IsActive = true,
            EmailVerified = true
        });

        // Seed test products
        context.Products.AddRange(
            new Product
            {
                ProductId = 1,
                ProductName = "Test Product 1",
                Slug = "test-product-1",
                BasePrice = 100000,
                IsActive = true
            },
            new Product
            {
                ProductId = 2,
                ProductName = "Test Product 2",
                Slug = "test-product-2",
                BasePrice = 200000,
                IsActive = true
            }
        );

        context.SaveChanges();
    }
}
```

### 3.2. API Integration Tests

```csharp
public class ProductAPITests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory<Program> _factory;

    public ProductAPITests(CustomWebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetProducts_ShouldReturnSuccessStatusCode()
    {
        // Act
        var response = await _client.GetAsync("/api/products");

        // Assert
        response.EnsureSuccessStatusCode();
        response.Content.Headers.ContentType.ToString()
            .Should().Contain("application/json");
    }

    [Fact]
    public async Task GetProductDetails_WithValidSlug_ShouldReturnProduct()
    {
        // Act
        var response = await _client.GetAsync("/api/products/test-product-1");
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiResponse<ProductDto>>(content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Success.Should().BeTrue();
        result.Data.ProductName.Should().Be("Test Product 1");
    }

    [Fact]
    public async Task GetProductDetails_WithInvalidSlug_ShouldReturn404()
    {
        // Act
        var response = await _client.GetAsync("/api/products/non-existent-product");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
```

### 3.3. Checkout Workflow Tests

```csharp
public class CheckoutWorkflowTests : IClassFixture<CustomWebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CheckoutWorkflowTests(CustomWebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CompleteCheckoutWorkflow_ShouldSucceed()
    {
        // Step 1: Login
        var loginDto = new LoginDto
        {
            Email = "test@example.com",
            Password = "Password123!"
        };

        var loginResponse = await _client.PostAsJsonAsync("/api/account/login", loginDto);
        loginResponse.EnsureSuccessStatusCode();

        // Step 2: Add to cart
        var addToCartDto = new AddToCartDto
        {
            ProductId = 1,
            VariantId = 1,
            Quantity = 2
        };

        var cartResponse = await _client.PostAsJsonAsync("/api/cart/add", addToCartDto);
        cartResponse.EnsureSuccessStatusCode();

        // Step 3: Create order
        var createOrderDto = new CreateOrderDto
        {
            AddressId = 1,
            PaymentMethod = PaymentMethod.COD
        };

        var orderResponse = await _client.PostAsJsonAsync("/api/orders/create", createOrderDto);
        orderResponse.EnsureSuccessStatusCode();

        var orderContent = await orderResponse.Content.ReadAsStringAsync();
        var orderResult = JsonSerializer.Deserialize<ApiResponse<OrderDto>>(orderContent);

        // Assert
        orderResult.Success.Should().BeTrue();
        orderResult.Data.OrderCode.Should().StartWith("ORD");
        orderResult.Data.Status.Should().Be(OrderStatus.Pending);
    }
}
```

---

## 4. E2E Testing

### 4.1. Page Object Model

```csharp
public class HomePage
{
    private readonly IWebDriver _driver;

    public HomePage(IWebDriver driver)
    {
        _driver = driver;
    }

    public void NavigateTo()
    {
        _driver.Navigate().GoToUrl("https://localhost:7001");
    }

    public void SearchProduct(string keyword)
    {
        var searchBox = _driver.FindElement(By.Id("search-input"));
        searchBox.SendKeys(keyword);
        searchBox.Submit();
    }

    public void ClickProduct(string productName)
    {
        var productLink = _driver.FindElement(By.LinkText(productName));
        productLink.Click();
    }
}

public class ProductPage
{
    private readonly IWebDriver _driver;

    public ProductPage(IWebDriver driver)
    {
        _driver = driver;
    }

    public void SelectSize(string size)
    {
        var sizeDropdown = new SelectElement(_driver.FindElement(By.Id("size-select")));
        sizeDropdown.SelectByText(size);
    }

    public void SelectColor(string color)
    {
        var colorButton = _driver.FindElement(By.CssSelector($"[data-color='{color}']"));
        colorButton.Click();
    }

    public void SetQuantity(int quantity)
    {
        var quantityInput = _driver.FindElement(By.Id("quantity-input"));
        quantityInput.Clear();
        quantityInput.SendKeys(quantity.ToString());
    }

    public void AddToCart()
    {
        var addToCartButton = _driver.FindElement(By.Id("add-to-cart-btn"));
        addToCartButton.Click();
    }

    public bool IsSuccessMessageDisplayed()
    {
        try
        {
            var alert = _driver.FindElement(By.CssSelector(".alert-success"));
            return alert.Displayed;
        }
        catch (NoSuchElementException)
        {
            return false;
        }
    }
}
```

### 4.2. E2E Test Scenarios

```csharp
public class ProductPurchaseTests : IDisposable
{
    private readonly IWebDriver _driver;
    private readonly HomePage _homePage;
    private readonly ProductPage _productPage;

    public ProductPurchaseTests()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless"); // Run in headless mode for CI/CD
        _driver = new ChromeDriver(options);
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);

        _homePage = new HomePage(_driver);
        _productPage = new ProductPage(_driver);
    }

    [Fact]
    public void AddProductToCart_ShouldSucceed()
    {
        // Arrange
        _homePage.NavigateTo();

        // Act
        _homePage.SearchProduct("Áo Thun");
        _homePage.ClickProduct("Áo Thun Basic");

        _productPage.SelectSize("M");
        _productPage.SelectColor("Trắng");
        _productPage.SetQuantity(2);
        _productPage.AddToCart();

        // Assert
        _productPage.IsSuccessMessageDisplayed().Should().BeTrue();
    }

    public void Dispose()
    {
        _driver?.Quit();
        _driver?.Dispose();
    }
}
```

---

## 5. Performance Testing

### 5.1. Load Testing with k6

```javascript
// load-test.js
import http from "k6/http";
import { check, sleep } from "k6";

export let options = {
  stages: [
    { duration: "2m", target: 100 }, // Ramp up to 100 users
    { duration: "5m", target: 100 }, // Stay at 100 users
    { duration: "2m", target: 0 }, // Ramp down to 0 users
  ],
  thresholds: {
    http_req_duration: ["p(95)<500"], // 95% of requests should be below 500ms
    http_req_failed: ["rate<0.01"], // Error rate should be less than 1%
  },
};

export default function () {
  // Test homepage
  let homeResponse = http.get("https://localhost:7001");
  check(homeResponse, {
    "homepage status is 200": (r) => r.status === 200,
    "homepage loaded in <500ms": (r) => r.timings.duration < 500,
  });

  sleep(1);

  // Test product listing
  let productsResponse = http.get(
    "https://localhost:7001/api/products?pageSize=12"
  );
  check(productsResponse, {
    "products API status is 200": (r) => r.status === 200,
    "products API loaded in <300ms": (r) => r.timings.duration < 300,
  });

  sleep(1);

  // Test product details
  let productDetailResponse = http.get(
    "https://localhost:7001/api/products/ao-thun-basic"
  );
  check(productDetailResponse, {
    "product detail status is 200": (r) => r.status === 200,
    "product detail loaded in <400ms": (r) => r.timings.duration < 400,
  });

  sleep(2);
}
```

Run load test:

```powershell
k6 run load-test.js
```

---

## 6. Security Testing

### 6.1. Authentication Tests

```csharp
[Fact]
public async Task AccessProtectedEndpoint_WithoutAuth_ShouldReturn401()
{
    // Act
    var response = await _client.GetAsync("/api/profile");

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
}

[Fact]
public async Task AccessAdminEndpoint_AsCustomer_ShouldReturn403()
{
    // Arrange - Login as customer
    await LoginAsCustomer();

    // Act
    var response = await _client.GetAsync("/api/admin/dashboard");

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
}
```

### 6.2. SQL Injection Tests

```csharp
[Theory]
[InlineData("' OR '1'='1")]
[InlineData("'; DROP TABLE Users;--")]
[InlineData("1' UNION SELECT * FROM Users--")]
public async Task SearchProducts_WithSQLInjection_ShouldBeSafe(string maliciousInput)
{
    // Act
    var response = await _client.GetAsync($"/api/products/search?q={maliciousInput}");

    // Assert
    response.StatusCode.Should().Be(HttpStatusCode.OK);
    // Database should still be intact
    var db = _factory.Services.GetRequiredService<ApplicationDbContext>();
    var usersCount = await db.Users.CountAsync();
    usersCount.Should().BeGreaterThan(0);
}
```

### 6.3. XSS Tests

```csharp
[Theory]
[InlineData("<script>alert('XSS')</script>")]
[InlineData("<img src=x onerror=alert('XSS')>")]
public async Task CreateReview_WithXSSPayload_ShouldBeSanitized(string maliciousComment)
{
    // Arrange
    var reviewDto = new CreateReviewDto
    {
        ProductId = 1,
        Rating = 5,
        Comment = maliciousComment
    };

    // Act
    var response = await _client.PostAsJsonAsync("/api/reviews", reviewDto);

    // Assert
    response.EnsureSuccessStatusCode();

    // Verify comment is sanitized
    var db = _factory.Services.GetRequiredService<ApplicationDbContext>();
    var review = await db.Reviews.FirstOrDefaultAsync(r => r.ProductId == 1);
    review.Comment.Should().NotContain("<script>");
    review.Comment.Should().NotContain("onerror");
}
```

---

## 7. Test Data Management

### 7.1. Test Data Builder

```csharp
public class TestDataBuilder
{
    private readonly ApplicationDbContext _context;

    public TestDataBuilder(ApplicationDbContext context)
    {
        _context = context;
    }

    public User CreateUser(string email = "test@example.com", string role = "Customer")
    {
        var roleEntity = _context.Roles.FirstOrDefault(r => r.RoleName == role);
        var user = new User
        {
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            FullName = "Test User",
            RoleId = roleEntity.RoleId,
            IsActive = true,
            EmailVerified = true,
            LoyaltyPoints = 0
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return user;
    }

    public Product CreateProduct(string name = "Test Product", decimal price = 100000)
    {
        var category = _context.Categories.FirstOrDefault()
            ?? new Category { CategoryName = "Test Category", Slug = "test-category" };

        var product = new Product
        {
            ProductName = name,
            Slug = name.ToLower().Replace(" ", "-"),
            BasePrice = price,
            CategoryId = category.CategoryId,
            IsActive = true
        };

        _context.Products.Add(product);
        _context.SaveChanges();

        return product;
    }

    public Order CreateOrder(int userId, OrderStatus status = OrderStatus.Pending)
    {
        var order = new Order
        {
            UserId = userId,
            OrderCode = $"ORD{DateTime.Now:yyyyMMddHHmmss}",
            Status = status,
            PaymentMethod = PaymentMethod.COD,
            PaymentStatus = PaymentStatus.Unpaid,
            SubTotal = 100000,
            ShippingFee = 30000,
            TotalAmount = 130000,
            RecipientName = "Test Recipient",
            RecipientPhone = "0901234567",
            ShippingAddress = "Test Address",
            City = "Test City"
        };

        _context.Orders.Add(order);
        _context.SaveChanges();

        return order;
    }
}
```

### 7.2. Database Cleanup

```csharp
public class DatabaseFixture : IDisposable
{
    public ApplicationDbContext Context { get; private set; }

    public DatabaseFixture()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        Context = new ApplicationDbContext(options);
        Context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Context.Database.EnsureDeleted();
        Context.Dispose();
    }
}

[CollectionDefinition("Database collection")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    // This class has no code, and is never created.
    // Its purpose is simply to be the place to apply [CollectionDefinition]
}
```

---

## 8. CI/CD Integration

### 8.1. GitHub Actions Workflow

```yaml
# .github/workflows/test.yml
name: Run Tests

on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main, develop]

jobs:
  test:
    runs-on: windows-latest

    steps:
      - uses: actions/checkout@v3

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: 8.0.x

      - name: Restore dependencies
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore

      - name: Run Unit Tests
        run: dotnet test MINHTAM.UnitTests/MINHTAM.UnitTests.csproj --no-build --verbosity normal --collect:"XPlat Code Coverage"

      - name: Run Integration Tests
        run: dotnet test MINHTAM.IntegrationTests/MINHTAM.IntegrationTests.csproj --no-build --verbosity normal

      - name: Upload coverage reports to Codecov
        uses: codecov/codecov-action@v3
        with:
          token: ${{ secrets.CODECOV_TOKEN }}
```

### 8.2. Test Coverage Report

```powershell
# Generate coverage report
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura

# Generate HTML report
reportgenerator -reports:coverage.cobertura.xml -targetdir:coveragereport -reporttypes:Html

# Open report
Start-Process coveragereport/index.html
```

### 8.3. Test Naming Convention

```
[UnitOfWork]_[StateUnderTest]_[ExpectedBehavior]

Examples:
- RegisterAsync_WithValidData_ShouldCreateUser
- LoginAsync_WithInvalidPassword_ShouldThrowException
- AddToCartAsync_WithInsufficientStock_ShouldThrowException
- CreateOrderAsync_WithValidCart_ShouldGenerateOrderCode
```

---

## Best Practices

### ✅ DO

- Write tests first (TDD) when possible
- Keep tests independent and isolated
- Use meaningful test names
- Mock external dependencies
- Test edge cases and error handling
- Maintain test data builders
- Run tests in CI/CD pipeline
- Aim for 80%+ code coverage

### ❌ DON'T

- Don't test framework code
- Don't write flaky tests
- Don't share state between tests
- Don't skip cleanup
- Don't ignore failing tests
- Don't test implementation details

---

**Version**: 1.0.0  
**Last Updated**: November 26, 2025
