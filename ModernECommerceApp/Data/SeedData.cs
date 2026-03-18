using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ModernECommerceApp.Models;

namespace ModernECommerceApp.Data
{
    public class SeedData
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<SeedData> _logger;
        public SeedData(IServiceProvider serviceProvider, ILogger<SeedData> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }
        public async Task InitializeAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            //Ensure databse is created and migrated
            await context.Database.EnsureCreatedAsync();

            try
            {
                _logger.LogInformation("Starting database seeding...");

                //Create roles
                await CreateRolesAsync(roleManager);

                //Create users
                var adminUser = await CreateUserAsync(userManager, "admin@ecommerce.com", "Admin@123", "Admin", "User", "1234567890", true, false);
                var vendorUser = await CreateUserAsync(userManager, "vendor@ecommerce.com", "Vendor@123", "Vendor", "User", "1234567890", false, true);
                var regularUser = await CreateUserAsync(userManager, "user@ecommerce.com", "User@123", "Regular", "User", "1234567890", false, false);

                //Asign roles
                await AssignRoleAsync(userManager, adminUser, "Admin");
                await AssignRoleAsync(userManager, vendorUser, "Vendor");
                await AssignRoleAsync(userManager, regularUser, "User");

                //Seed categories
                await SeedCategoriesAsync(context);

                //Seed products
                await SeedProductsAsync(context, vendorUser.Id);

                _logger.LogInformation("Database seeded successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occured while seeding the database.");
                throw;
            }
        }

        private async Task CreateRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roleNames = { "Admin", "Vendor", "User" };
            foreach (var roleName in roleNames)
            {
                var roleExist = await roleManager.RoleExistsAsync(roleName);
                if (!roleExist)
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                    _logger.LogInformation($"Created role : {roleName}");
                }
            }
        }

        private async Task<ApplicationUser> CreateUserAsync(UserManager<ApplicationUser> userManager, string email, string password, string firstName, string lastName, string phoneNumber, bool isAdmin, bool isVendor)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    PhoneNumber = phoneNumber,
                    IsAdmin = isAdmin,
                    IsVendor = isVendor,
                    Address = "37, Chilmapur near Jama Masjid",
                    City = "Gorakhpur",
                    State = "Uttar Pradesh",
                    ZipCode = "273016",
                    EmailConfirmed = true //Important for testing
                };

                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError($"Failed to create user {email} : {errors}");
                    throw new Exception($"Failed to create user {email} : {errors}");
                }

                _logger.LogInformation($"Created User : {email}");
            }
            return user;
        }

        private async Task AssignRoleAsync(UserManager<ApplicationUser> userManager, ApplicationUser user, string role)
        {
            if (!await userManager.IsInRoleAsync(user, role))
            {
                var result = await userManager.AddToRoleAsync(user, role);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError($"Failed to assign role {role} to user {user.Email} : {errors}");
                    throw new Exception($"Failed to assign role {role} to user {user.Email} : {errors}");
                }

                _logger.LogInformation($"Assigned role {role} to user : {user.Email}");
            }
        }

        private async Task SeedCategoriesAsync(ApplicationDbContext context)
        {
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
			        //Electronics & Tech
			        new Category{Name="Smartphones",Description="Mobile phones and smartphones", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Laptop & Computers",Description="Laptops, desktop and computer accessories",ImageUrl="",IsActive=true},
                    new Category{Name="Audio & Headphones", Description="Headphones, speakers and audio equipment",ImageUrl="",IsActive=true},
                    new Category{Name="Cameras & Photography", Description="Cameras, lenses and photography gear",ImageUrl="",IsActive=true},
                    new Category{Name="Gaming",Description="Video games, consoles and gaming accessories",ImageUrl="",IsActive=true},
                    new Category{Name="Wearable Technology", Description="Smartwatches, fitness trackers and wearables",ImageUrl="",IsActive=true},
                    new Category{Name="Home Appliances",Description="Home and kitchen appliances",ImageUrl="",IsActive=true},
                    new Category{Name="TV & Home Theater",Description="Televisions and home entertainment systems",ImageUrl="",IsActive=true},
			
			        //Fashion & Clothing
			        new Category{Name="Men's Clothing",Description="Clothing for men", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Women's Clothing",Description="Clothing for women", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Kids & Baby",Description="Clothing for kids and babies", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Shoes & Footwear",Description="Shoes, sneakers and footwear", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Accessories",Description="Fashion accessories and jewellery", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Sportswear",Description="Athletic and sport clothing", ImageUrl="https://images.unsplaces.com",IsActive=true},
            
                    //Home & Living
			        new Category{Name="Furniture",Description="Home and offcie furniture", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Home Decor",Description="Home decoration and accesories", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Kitchen & Dining",Description="Kitchenware and dining essentials", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Bed & Bath",Description="Bedding and bathroom essentials", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Gardening & Outdoor",Description="Garden tools and outdoor living", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Lighting",Description="Indoor and outdoor lighting", ImageUrl="https://images.unsplaces.com",IsActive=true},
            
                    //Health & Beauty
			        new Category{Name="Skincare",Description="Facial and body skincare products", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Makeup & Cosmetics",Description="Makeup and cosmetic products", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Hair Care",Description="Hair care products and styling tools", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Fragrances",Description="Perfumes and colognes", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Personal Carer",Description="Personal hygiene and care products", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Vitamins & Supplements",Description="Health supplements and vitamins", ImageUrl="https://images.unsplaces.com",IsActive=true},
            
                    //Sports & Outdoors
			        new Category{Name="Exercise Equipment",Description="Fitness and exercise equipment", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Outdoor Recreation",Description="Camping and outdoor gear", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Team Sports",Description="Sports equipment for team games", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Cycling",Description="Bicycles and clycling accessories", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Water Sports",Description="Swimming and water sports equipment", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    //new Category{Name="Vitamins & Supplements",Description="Health supplements and vitamins", ImageUrl="https://images.unsplaces.com",IsActive=true}
            
                    //Other Categories
			        new Category{Name="Books & Media",Description="Books, movies and music", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Toy & Games",Description="Toys and games for all ages", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Automotive",Description="Car accessories and automotive parts", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Pet Supplies",Description="Pet food and accessories", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Office Supplies",Description="Office and school supplies", ImageUrl="https://images.unsplaces.com",IsActive=true},
                    new Category{Name="Jewellery",Description="Fine jewellery and watches", ImageUrl="https://images.unsplaces.com",IsActive=true}

                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
                _logger.LogInformation("Categories seeded successfully.");
            }
        }

        private async Task SeedProductsAsync(ApplicationDbContext context, string vendorId)
        {
            if (!await context.Products.AnyAsync())
            {
                //Get All Categories
                var smartphones = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Smartphones");
                var laptops = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Laptops & Computers");
                var audio = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Audio & Headphones");
                var cameras = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Cameras & Photography");
                var gaming = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Gaming");
                var wearables = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Wearable Technology");
                var appliances = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Home Appliances");
                var tv = await context.Categories.FirstOrDefaultAsync(c => c.Name == "TV & Home Theater");
                var mensClothing = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Men's Clothing");
                var womensClothing = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Women's Clothing");
                var kids = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Kids & Baby");
                var shoes = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Shoes & Footwear");
                var accessories = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Accessories");
                var sportswear = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Sportswear");
                var furniture = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Furniture");
                var decor = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Home Decor");
                var kitchen = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Kitchen & Dining");
                var bedBath = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Bed & Bath");
                var skincare = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Skincare");
                var makeup = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Makeup & Cosmetics");
                var haircare = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Hair Care");
                var fragrances = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Fragrances");
                var exercise = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Exercise Equipment");
                var outdoor = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Outdoor Recreation");
                var books = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Books & Media");
                var toys = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Toys & Games");
                var automotive = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Automotive");
                var pets = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Pet Supplies");
                var office = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Office Suppliers");
                var jewellery = await context.Categories.FirstOrDefaultAsync(c => c.Name == "Jewellery");

                var products = new List<Product>
                {
	                //Smartphones (8 products)
	                new Product{Name="iPhone 15 Pro",Description="Latest Apple smartphone with A17 Pro chip",Price=180000.99m,DiscountPrice=12000,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},

                    new Product{Name="Samsung Galaxy 524",Description="Android flagship with advanced camera",Price=155000,DiscountPrice=12000,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},

                    new Product{Name="OnePlus 12",Description="Fast and smooth Android experience",Price=120000,DiscountPrice=12000,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},

                    new Product{Name="Goole Pixel 8",Description="Pure Android experience with best-in-class camera",Price=90000,DiscountPrice=12000,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},

                    new Product{Name="Xiaomi 14",Description="Feature-packed smartphone at great value",Price=60000,DiscountPrice=12000,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},

                    new Product{Name="iPhone 14",Description="Previous generation iPhone still powerful",Price=120000,DiscountPrice=12000,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},

                    new Product{Name="Samsung Galaxy Z Flips",Description="Compact foldable smartphone",Price=180000,DiscountPrice=12000,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},

                    new Product{Name="Motorola Edge 40",Description="Mid-range smartphone with premium features",Price=85000,DiscountPrice=12000,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
	
	                //Laptops & Computers (10 Products)
	                new Product{Name="",Description="",Price=70000,DiscountPrice=2200,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=95000,DiscountPrice=3500,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=60000,DiscountPrice=1500,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=45000,DiscountPrice=1200,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=30000,DiscountPrice=900,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=22000,DiscountPrice=600,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=16000,DiscountPrice=4500,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=12000,DiscountPrice=300,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=11300,DiscountPrice=150,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},

                    //Laptops & Computers (10 Products)
	                new Product{Name="",Description="",Price=70000,DiscountPrice=2200,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=95000,DiscountPrice=3500,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=60000,DiscountPrice=1500,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=45000,DiscountPrice=1200,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=30000,DiscountPrice=900,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=22000,DiscountPrice=600,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=16000,DiscountPrice=4500,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=12000,DiscountPrice=300,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true},
                    new Product{Name="",Description="",Price=11300,DiscountPrice=150,StockQuantity=50,ImageUrl="",CategoryId=smartphones.Id,VendorId=vendorId,IsActive=true}
                };

                await context.Products.AddRangeAsync(products);
                await context.SaveChangesAsync();
                _logger.LogInformation("Products seeded successfully.");

            }
        }
    }
}
