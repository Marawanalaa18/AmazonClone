using AmazonClone.Data;
using AmazonClone.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AmazonClone.Services
{
    /// <summary>
    /// Service for seeding initial database data
    /// </summary>
    public class SeedDataService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public SeedDataService(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Main method to seed all data
        /// </summary>
        public async Task SeedAsync()
        {
            try
            {
                // Ensure roles exist
                await EnsureRolesAsync();

                // Seed categories if not already seeded
                if (!_context.Categories.Any())
                {
                    await SeedCategoriesAsync();
                }

                // Seed brands if not already seeded
                if (!_context.Brands.Any())
                {
                    await SeedBrandsAsync();
                }

                // Seed products if not already seeded
                if (!_context.Products.Any())
                {
                    await SeedProductsAsync();
                }

                // Seed users if not already seeded
                if (!_context.Users.Any(u => u.UserName == "admin@amazonclone.com"))
                {
                    await SeedUsersAsync();
                }

                await _context.SaveChangesAsync();
                Console.WriteLine("✅ Database seeding completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error seeding database: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Ensure all required roles exist
        /// </summary>
        private async Task EnsureRolesAsync()
        {
            var adminRole = await _roleManager.FindByNameAsync("Admin");
            if (adminRole == null)
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            var customerRole = await _roleManager.FindByNameAsync("Customer");
            if (customerRole == null)
            {
                await _roleManager.CreateAsync(new IdentityRole("Customer"));
            }
        }

        /// <summary>
        /// Seed categories with hierarchy
        /// </summary>
        private async Task SeedCategoriesAsync()
        {
            var categories = new List<Category>
            {
                // Electronics (Parent)
                new Category
                {
                    Name = "Electronics",
                    Description = "Electronic devices and gadgets",
                    DisplayOrder = 1,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Electronics"
                },

                // Computers (Child of Electronics)
                new Category
                {
                    Name = "Computers",
                    Description = "Laptops, desktops, and accessories",
                    DisplayOrder = 2,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Computers"
                },

                // Smartphones (Child of Electronics)
                new Category
                {
                    Name = "Smartphones",
                    Description = "Mobile phones and tablets",
                    DisplayOrder = 3,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Smartphones"
                },

                // Fashion (Parent)
                new Category
                {
                    Name = "Fashion",
                    Description = "Clothing, shoes, and accessories",
                    DisplayOrder = 4,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Fashion"
                },

                // Men's Clothing (Child of Fashion)
                new Category
                {
                    Name = "Men's Clothing",
                    Description = "Shirts, pants, jackets for men",
                    DisplayOrder = 5,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Mens+Clothing"
                },

                // Women's Clothing (Child of Fashion)
                new Category
                {
                    Name = "Women's Clothing",
                    Description = "Dresses, tops, pants for women",
                    DisplayOrder = 6,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Womens+Clothing"
                },

                // Books (Parent)
                new Category
                {
                    Name = "Books",
                    Description = "Physical and digital books",
                    DisplayOrder = 7,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Books"
                },

                // Home & Kitchen (Parent)
                new Category
                {
                    Name = "Home & Kitchen",
                    Description = "Home appliances and kitchen tools",
                    DisplayOrder = 8,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Home+Kitchen"
                },

                // Sports & Outdoors (Parent)
                new Category
                {
                    Name = "Sports & Outdoors",
                    Description = "Sports equipment and outdoor gear",
                    DisplayOrder = 9,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Sports+Outdoors"
                },

                // Beauty & Personal Care (Parent)
                new Category
                {
                    Name = "Beauty & Personal Care",
                    Description = "Skincare, cosmetics, and grooming products",
                    DisplayOrder = 10,
                    IsActive = true,
                    ImageUrl = "https://via.placeholder.com/300x300?text=Beauty"
                }
            };

            // Add parent-child relationships
            var computers = categories.First(c => c.Name == "Computers");
            var smartphones = categories.First(c => c.Name == "Smartphones");
            var electronics = categories.First(c => c.Name == "Electronics");
            electronics.ChildCategories.Add(computers);
            electronics.ChildCategories.Add(smartphones);

            var mensClothing = categories.First(c => c.Name == "Men's Clothing");
            var womensClothing = categories.First(c => c.Name == "Women's Clothing");
            var fashion = categories.First(c => c.Name == "Fashion");
            fashion.ChildCategories.Add(mensClothing);
            fashion.ChildCategories.Add(womensClothing);

            _context.Categories.AddRange(categories);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Seed brands
        /// </summary>
        private async Task SeedBrandsAsync()
        {
            var brands = new List<Brand>
            {
                new Brand { Name = "Apple", Description = "Premium electronics and computers", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=Apple" },
                new Brand { Name = "Samsung", Description = "Electronics and smartphones", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=Samsung" },
                new Brand { Name = "Dell", Description = "Computers and laptops", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=Dell" },
                new Brand { Name = "HP", Description = "Computing devices", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=HP" },
                new Brand { Name = "Lenovo", Description = "Computers and accessories", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=Lenovo" },
                new Brand { Name = "Sony", Description = "Electronics and entertainment", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=Sony" },
                new Brand { Name = "LG", Description = "Electronics manufacturer", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=LG" },
                new Brand { Name = "Nike", Description = "Sports and athletic wear", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=Nike" },
                new Brand { Name = "Adidas", Description = "Sports equipment and apparel", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=Adidas" },
                new Brand { Name = "Puma", Description = "Sports and lifestyle brand", IsActive = true, LogoUrl = "https://via.placeholder.com/200x100?text=Puma" },
            };

            _context.Brands.AddRange(brands);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Seed products
        /// </summary>
        private async Task SeedProductsAsync()
        {
            var categories = await _context.Categories.ToListAsync();
            var brands = await _context.Brands.ToListAsync();

            // Get references for easier access
            var smartphones = categories.First(c => c.Name == "Smartphones");
            var computers = categories.First(c => c.Name == "Computers");
            var mensClothing = categories.First(c => c.Name == "Men's Clothing");
            var womensClothing = categories.First(c => c.Name == "Women's Clothing");
            var books = categories.First(c => c.Name == "Books");
            var homeKitchen = categories.First(c => c.Name == "Home & Kitchen");
            var sportsOutdoors = categories.First(c => c.Name == "Sports & Outdoors");
            var beauty = categories.First(c => c.Name == "Beauty & Personal Care");

            var apple = brands.First(b => b.Name == "Apple");
            var samsung = brands.First(b => b.Name == "Samsung");
            var dell = brands.First(b => b.Name == "Dell");
            var hp = brands.First(b => b.Name == "HP");
            var lenovo = brands.First(b => b.Name == "Lenovo");
            var sony = brands.First(b => b.Name == "Sony");
            var lg = brands.First(b => b.Name == "LG");
            var nike = brands.First(b => b.Name == "Nike");
            var adidas = brands.First(b => b.Name == "Adidas");
            var puma = brands.First(b => b.Name == "Puma");

            var products = new List<Product>
            {
                // Electronics - Smartphones
                new Product
                {
                    Name = "iPhone 15 Pro",
                    Description = "Latest Apple flagship smartphone with advanced camera system and A17 Pro chip",
                    Price = 999.99m,
                    DiscountPrice = 899.99m,
                    StockQuantity = 50,
                    SKU = "IP15-PRO-001",
                    Category = smartphones,
                    CategoryId = smartphones.Id,
                    Brand = apple,
                    BrandId = apple.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=iPhone+15+Pro",
                    IsActive = true,
                    AverageRating = 4.8m,
                    ReviewCount = 245
                },
                new Product
                {
                    Name = "Samsung Galaxy S24",
                    Description = "Premium Android smartphone with 120Hz display and powerful processor",
                    Price = 899.99m,
                    DiscountPrice = 799.99m,
                    StockQuantity = 45,
                    SKU = "SAM-S24-001",
                    Category = smartphones,
                    CategoryId = smartphones.Id,
                    Brand = samsung,
                    BrandId = samsung.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Galaxy+S24",
                    IsActive = true,
                    AverageRating = 4.7m,
                    ReviewCount = 180
                },
                new Product
                {
                    Name = "Google Pixel 8",
                    Description = "Google's flagship phone with excellent camera AI and Tensor chip",
                    Price = 799.99m,
                    DiscountPrice = 699.99m,
                    StockQuantity = 30,
                    SKU = "GOOG-PIX8-001",
                    Category = smartphones,
                    CategoryId = smartphones.Id,
                    Brand = sony,
                    BrandId = sony.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Pixel+8",
                    IsActive = true,
                    AverageRating = 4.6m,
                    ReviewCount = 156
                },

                // Computers - Laptops
                new Product
                {
                    Name = "MacBook Pro 14\"",
                    Description = "Professional laptop with M3 Max chip, ideal for creative work",
                    Price = 1999.99m,
                    DiscountPrice = 1799.99m,
                    StockQuantity = 25,
                    SKU = "MB-PRO14-001",
                    Category = computers,
                    CategoryId = computers.Id,
                    Brand = apple,
                    BrandId = apple.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=MacBook+Pro+14",
                    IsActive = true,
                    AverageRating = 4.9m,
                    ReviewCount = 320
                },
                new Product
                {
                    Name = "Dell XPS 13",
                    Description = "Ultraportable laptop with stunning InfinityEdge display",
                    Price = 1299.99m,
                    DiscountPrice = 1099.99m,
                    StockQuantity = 35,
                    SKU = "DELL-XPS13-001",
                    Category = computers,
                    CategoryId = computers.Id,
                    Brand = dell,
                    BrandId = dell.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Dell+XPS+13",
                    IsActive = true,
                    AverageRating = 4.7m,
                    ReviewCount = 210
                },
                new Product
                {
                    Name = "HP Pavilion 15",
                    Description = "Versatile laptop for everyday computing and entertainment",
                    Price = 599.99m,
                    DiscountPrice = 499.99m,
                    StockQuantity = 60,
                    SKU = "HP-PAV15-001",
                    Category = computers,
                    CategoryId = computers.Id,
                    Brand = hp,
                    BrandId = hp.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=HP+Pavilion+15",
                    IsActive = true,
                    AverageRating = 4.3m,
                    ReviewCount = 145
                },
                new Product
                {
                    Name = "Lenovo ThinkPad X1",
                    Description = "Business laptop with excellent keyboard and durability",
                    Price = 1399.99m,
                    DiscountPrice = 1199.99m,
                    StockQuantity = 40,
                    SKU = "LEN-X1-001",
                    Category = computers,
                    CategoryId = computers.Id,
                    Brand = lenovo,
                    BrandId = lenovo.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=ThinkPad+X1",
                    IsActive = true,
                    AverageRating = 4.6m,
                    ReviewCount = 189
                },

                // Fashion - Men's Clothing
                new Product
                {
                    Name = "Nike Sports T-Shirt",
                    Description = "Comfortable moisture-wicking sports t-shirt",
                    Price = 49.99m,
                    DiscountPrice = 34.99m,
                    StockQuantity = 200,
                    SKU = "NIKE-TSH-001",
                    Category = mensClothing,
                    CategoryId = mensClothing.Id,
                    Brand = nike,
                    BrandId = nike.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Nike+T-Shirt",
                    IsActive = true,
                    AverageRating = 4.4m,
                    ReviewCount = 523
                },
                new Product
                {
                    Name = "Adidas Running Shoes",
                    Description = "Professional running shoes with responsive cushioning",
                    Price = 129.99m,
                    DiscountPrice = 89.99m,
                    StockQuantity = 150,
                    SKU = "ADIDAS-RUN-001",
                    Category = mensClothing,
                    CategoryId = mensClothing.Id,
                    Brand = adidas,
                    BrandId = adidas.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Adidas+Shoes",
                    IsActive = true,
                    AverageRating = 4.5m,
                    ReviewCount = 687
                },
                new Product
                {
                    Name = "Casual Denim Jeans",
                    Description = "Classic denim jeans for everyday wear",
                    Price = 79.99m,
                    DiscountPrice = null,
                    StockQuantity = 180,
                    SKU = "DENIM-001",
                    Category = mensClothing,
                    CategoryId = mensClothing.Id,
                    Brand = puma,
                    BrandId = puma.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Denim+Jeans",
                    IsActive = true,
                    AverageRating = 4.2m,
                    ReviewCount = 412
                },
                new Product
                {
                    Name = "Wool Winter Jacket",
                    Description = "Warm wool jacket perfect for cold weather",
                    Price = 199.99m,
                    DiscountPrice = 149.99m,
                    StockQuantity = 75,
                    SKU = "WOOL-JAK-001",
                    Category = mensClothing,
                    CategoryId = mensClothing.Id,
                    Brand = nike,
                    BrandId = nike.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Winter+Jacket",
                    IsActive = true,
                    AverageRating = 4.6m,
                    ReviewCount = 298
                },

                // Fashion - Women's Clothing
                new Product
                {
                    Name = "Summer Dress",
                    Description = "Light and comfortable summer dress",
                    Price = 69.99m,
                    DiscountPrice = 49.99m,
                    StockQuantity = 120,
                    SKU = "SUMMER-DRESS-001",
                    Category = womensClothing,
                    CategoryId = womensClothing.Id,
                    Brand = nike,
                    BrandId = nike.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Summer+Dress",
                    IsActive = true,
                    AverageRating = 4.3m,
                    ReviewCount = 342
                },
                new Product
                {
                    Name = "Athletic Leggings",
                    Description = "High-waist yoga leggings with pockets",
                    Price = 89.99m,
                    DiscountPrice = 69.99m,
                    StockQuantity = 200,
                    SKU = "ATHLETIC-LEG-001",
                    Category = womensClothing,
                    CategoryId = womensClothing.Id,
                    Brand = adidas,
                    BrandId = adidas.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Athletic+Leggings",
                    IsActive = true,
                    AverageRating = 4.7m,
                    ReviewCount = 501
                },
                new Product
                {
                    Name = "Casual Blazer",
                    Description = "Elegant casual blazer for professional look",
                    Price = 159.99m,
                    DiscountPrice = 119.99m,
                    StockQuantity = 60,
                    SKU = "BLAZER-001",
                    Category = womensClothing,
                    CategoryId = womensClothing.Id,
                    Brand = puma,
                    BrandId = puma.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Casual+Blazer",
                    IsActive = true,
                    AverageRating = 4.4m,
                    ReviewCount = 223
                },

                // Books
                new Product
                {
                    Name = "C# Programming Guide",
                    Description = "Comprehensive guide to C# programming language",
                    Price = 49.99m,
                    DiscountPrice = 39.99m,
                    StockQuantity = 100,
                    SKU = "CSHARP-GUIDE-001",
                    Category = books,
                    CategoryId = books.Id,
                    Brand = sony,
                    BrandId = sony.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=C%23+Guide",
                    IsActive = true,
                    AverageRating = 4.5m,
                    ReviewCount = 178
                },
                new Product
                {
                    Name = "ASP.NET Core in Action",
                    Description = "Learn ASP.NET Core web development",
                    Price = 59.99m,
                    DiscountPrice = 45.99m,
                    StockQuantity = 75,
                    SKU = "ASPNET-ACTION-001",
                    Category = books,
                    CategoryId = books.Id,
                    Brand = sony,
                    BrandId = sony.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=ASPNET+Core",
                    IsActive = true,
                    AverageRating = 4.6m,
                    ReviewCount = 245
                },
                new Product
                {
                    Name = "Design Patterns",
                    Description = "Mastering design patterns in software development",
                    Price = 54.99m,
                    DiscountPrice = null,
                    StockQuantity = 120,
                    SKU = "DESIGN-PAT-001",
                    Category = books,
                    CategoryId = books.Id,
                    Brand = lg,
                    BrandId = lg.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Design+Patterns",
                    IsActive = true,
                    AverageRating = 4.7m,
                    ReviewCount = 312
                },

                // Home & Kitchen
                new Product
                {
                    Name = "Stainless Steel Blender",
                    Description = "Powerful blender for smoothies and soups",
                    Price = 149.99m,
                    DiscountPrice = 99.99m,
                    StockQuantity = 80,
                    SKU = "BLENDER-001",
                    Category = homeKitchen,
                    CategoryId = homeKitchen.Id,
                    Brand = sony,
                    BrandId = sony.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Blender",
                    IsActive = true,
                    AverageRating = 4.6m,
                    ReviewCount = 289
                },
                new Product
                {
                    Name = "Non-Stick Cookware Set",
                    Description = "10-piece non-stick cookware set",
                    Price = 199.99m,
                    DiscountPrice = 149.99m,
                    StockQuantity = 60,
                    SKU = "COOKWARE-001",
                    Category = homeKitchen,
                    CategoryId = homeKitchen.Id,
                    Brand = samsung,
                    BrandId = samsung.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Cookware+Set",
                    IsActive = true,
                    AverageRating = 4.4m,
                    ReviewCount = 167
                },
                new Product
                {
                    Name = "Coffee Maker",
                    Description = "Programmable coffee maker with thermal carafe",
                    Price = 89.99m,
                    DiscountPrice = 69.99m,
                    StockQuantity = 90,
                    SKU = "COFFEE-001",
                    Category = homeKitchen,
                    CategoryId = homeKitchen.Id,
                    Brand = lg,
                    BrandId = lg.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Coffee+Maker",
                    IsActive = true,
                    AverageRating = 4.5m,
                    ReviewCount = 234
                },

                // Sports & Outdoors
                new Product
                {
                    Name = "Yoga Mat",
                    Description = "Premium non-slip yoga mat with carrying strap",
                    Price = 39.99m,
                    DiscountPrice = 29.99m,
                    StockQuantity = 150,
                    SKU = "YOGA-MAT-001",
                    Category = sportsOutdoors,
                    CategoryId = sportsOutdoors.Id,
                    Brand = nike,
                    BrandId = nike.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Yoga+Mat",
                    IsActive = true,
                    AverageRating = 4.4m,
                    ReviewCount = 456
                },
                new Product
                {
                    Name = "Camping Tent",
                    Description = "4-person waterproof camping tent",
                    Price = 249.99m,
                    DiscountPrice = 189.99m,
                    StockQuantity = 40,
                    SKU = "TENT-4P-001",
                    Category = sportsOutdoors,
                    CategoryId = sportsOutdoors.Id,
                    Brand = adidas,
                    BrandId = adidas.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Camping+Tent",
                    IsActive = true,
                    AverageRating = 4.6m,
                    ReviewCount = 178
                },
                new Product
                {
                    Name = "Bicycle Helmet",
                    Description = "Safety certified bicycle helmet with ventilation",
                    Price = 79.99m,
                    DiscountPrice = 59.99m,
                    StockQuantity = 120,
                    SKU = "HELMET-001",
                    Category = sportsOutdoors,
                    CategoryId = sportsOutdoors.Id,
                    Brand = puma,
                    BrandId = puma.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Bicycle+Helmet",
                    IsActive = true,
                    AverageRating = 4.5m,
                    ReviewCount = 312
                },

                // Beauty & Personal Care
                new Product
                {
                    Name = "Facial Cleanser",
                    Description = "Gentle daily facial cleanser for all skin types",
                    Price = 24.99m,
                    DiscountPrice = 19.99m,
                    StockQuantity = 200,
                    SKU = "FACIAL-CLEAN-001",
                    Category = beauty,
                    CategoryId = beauty.Id,
                    Brand = samsung,
                    BrandId = samsung.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Facial+Cleanser",
                    IsActive = true,
                    AverageRating = 4.3m,
                    ReviewCount = 567
                },
                new Product
                {
                    Name = "Moisturizing Lotion",
                    Description = "Rich moisturizing lotion with SPF 30",
                    Price = 34.99m,
                    DiscountPrice = 27.99m,
                    StockQuantity = 160,
                    SKU = "MOIST-LOT-001",
                    Category = beauty,
                    CategoryId = beauty.Id,
                    Brand = sony,
                    BrandId = sony.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Moisturizer",
                    IsActive = true,
                    AverageRating = 4.4m,
                    ReviewCount = 423
                },
                new Product
                {
                    Name = "Hair Dryer",
                    Description = "Ionic hair dryer with multiple heat settings",
                    Price = 69.99m,
                    DiscountPrice = 49.99m,
                    StockQuantity = 90,
                    SKU = "HAIR-DRY-001",
                    Category = beauty,
                    CategoryId = beauty.Id,
                    Brand = lg,
                    BrandId = lg.Id,
                    ImageUrl = "https://via.placeholder.com/400x400?text=Hair+Dryer",
                    IsActive = true,
                    AverageRating = 4.5m,
                    ReviewCount = 289
                }
            };

            _context.Products.AddRange(products);
            await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Seed admin and sample users
        /// </summary>
        private async Task SeedUsersAsync()
        {
            // Create admin user
            var adminUser = new IdentityUser
            {
                UserName = "admin@amazonclone.com",
                Email = "admin@amazonclone.com",
                EmailConfirmed = true,
                NormalizedUserName = "ADMIN@AMAZONCLONE.COM",
                NormalizedEmail = "ADMIN@AMAZONCLONE.COM"
            };

            var adminResult = await _userManager.CreateAsync(adminUser, "Admin@123456");
            if (adminResult.Succeeded)
            {
                await _userManager.AddToRoleAsync(adminUser, "Admin");
                Console.WriteLine("✅ Admin user created: admin@amazonclone.com");
            }

            // Create sample customer users
            var customerUsers = new List<(string email, string password)>
            {
                ("customer1@amazonclone.com", "Customer@123456"),
                ("customer2@amazonclone.com", "Customer@123456"),
                ("john.doe@email.com", "Customer@123456"),
                ("jane.smith@email.com", "Customer@123456"),
            };

            foreach (var (email, password) in customerUsers)
            {
                var customerUser = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    NormalizedUserName = email.ToUpper(),
                    NormalizedEmail = email.ToUpper()
                };

                var result = await _userManager.CreateAsync(customerUser, password);
                if (result.Succeeded)
                {
                    await _userManager.AddToRoleAsync(customerUser, "Customer");
                    
                    // Create cart for customer
                    var cart = new Cart { UserId = customerUser.Id };
                    _context.Carts.Add(cart);

                    // Create wishlist for customer
                    var wishlist = new Wishlist { UserId = customerUser.Id };
                    _context.Wishlists.Add(wishlist);

                    Console.WriteLine($"✅ Customer user created: {email}");
                }
            }

            // Create cart and wishlist for admin
            var adminCart = new Cart { UserId = adminUser.Id };
            _context.Carts.Add(adminCart);

            var adminWishlist = new Wishlist { UserId = adminUser.Id };
            _context.Wishlists.Add(adminWishlist);

            await _context.SaveChangesAsync();
        }
    }
}
