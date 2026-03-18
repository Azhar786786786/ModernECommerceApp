using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ModernECommerceApp.DTOs;
using ModernECommerceApp.Models;
using ModernECommerceApp.Repositories;

namespace ModernECommerceApp.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductRepository productRepository, IRepository<Category> categoryRepository, ILogger<ProductsController> logger)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _logger = logger;
        }


        public async Task<IActionResult> Index(int? categoryId, string searchTerm)
        {
            try
            {
                IEnumerable<Product> products;

                if (categoryId.HasValue)
                {
                    products = await _productRepository.GetProductsByCategoryAsync(categoryId.Value);
                    ViewBag.CategoryName = (await _categoryRepository.GetByIdAsync(categoryId.Value))?.Name;
                }
                else if (!string.IsNullOrEmpty(searchTerm))
                {
                    products = await _productRepository.SearchProductsAsync(searchTerm);
                    ViewBag.SearchTerm = searchTerm;
                }
                else
                {
                    products = await _productRepository.GetAllAsync();
                }

                var categories = await _categoryRepository.GetAllAsync();
                ViewBag.Categories = categories;

                return View(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading products index");
                TempData["ErrorMessage"] = "Error loading products. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                var relatedProducts = await _productRepository.GetProductsByCategoryAsync(product.CategoryId);
                relatedProducts = relatedProducts.Where(p => p.Id != id).Take(4);

                ViewBag.RelatedProducts = relatedProducts;
                return View(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading products details");
                TempData["ErrorMessage"] = "Error loading products details. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        [Authorize(Roles = "Admin,Vendor")]
        public async Task<IActionResult> Create()
        {
            try
            {
                await PopulateCategoriesViewBag();
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create product form");
                TempData["ErrorMessage"] = "Error loading form. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductDTO productDto)
        {
            try
            {
                _logger.LogInformation("Create product POST action started");

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Model state is invalid. Errors : {@Error}",
                    ModelState.Values.SelectMany(v => v.Errors));

                    await PopulateCategoriesViewBag();
                    return View(productDto);
                }

                //Additional validation
                if (productDto.DiscountPrice.HasValue && productDto.DiscountPrice >= productDto.Price)
                {
                    ModelState.AddModelError("DiscountPrice", "Discount price must be less than regualar price.");
                    await PopulateCategoriesViewBag();
                    return View(productDto);
                }

                var product = new Product
                {
                    Name = productDto.Name,
                    Description = productDto.Description,
                    Price = (decimal)productDto.Price,
                    DiscountPrice = productDto.DiscountPrice,
                    StockQuantity = productDto.StockQuantity,
                    ImageUrl = productDto.ImageUrl,
                    CategoryId = productDto.CategoryId,
                    VendorId = User.IsInRole("vendor") ? User.Identity.Name : productDto.VendorId,
                    IsActive = productDto.IsActive,
                    CreatedAt = DateTime.UtcNow
                };

                await _productRepository.AddAsync(product);

                _logger.LogInformation("Product created successfully : {ProductName}", product.Name);
                TempData["SuccessMessage"] = "Product created Successfully!";


                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create product form");
                TempData["ErrorMessage"] = "Error loading form. Please try again.";

                await PopulateCategoriesViewBag();
                return View(productDto);
            }
        }

        [Authorize(Roles = "Admin,Vendor")]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                //Check if user is vendor and owns this product
                if (User.IsInRole("Vendor") && product.VendorId != User.Identity.Name)
                {
                    return Forbid();
                }

                await PopulateCategoriesViewBag();

                var productDto = new ProductDTO
                {
                    Id = product.Id,
                    Name = product.Name,
                    Description = product.Description,
                    Price = product.Price,
                    DiscountPrice = (int)product.DiscountPrice,
                    StockQuantity = product.StockQuantity,
                    ImageUrl = product.ImageUrl,
                    CategoryId = product.CategoryId,
                    VendorId = product.VendorId,
                    IsActive = product.IsActive
                };

                return View(productDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading edit product form");
                TempData["ErrorMessage"] = "Error loading form. Please try again.";

                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Vendor")]
        public async Task<IActionResult> Edit(int id, ProductDTO productDto)
        {
            try
            {
                if (id != productDto.Id)
                {
                    return NotFound();
                }

                if (!ModelState.IsValid)
                {
                    await PopulateCategoriesViewBag();
                    return View(productDto);
                }

                //Additional validation
                if (productDto.DiscountPrice.HasValue && productDto.DiscountPrice >= productDto.Price)
                {
                    ModelState.AddModelError("DiscountPrice", "Discount price must be less thatn regular price.");
                    await PopulateCategoriesViewBag();
                    return View(productDto);
                }

                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                //Check if user is vendor and owns this product
                if (User.IsInRole("Vendor") && product.VendorId != User.Identity.Name)
                {
                    return Forbid();
                }

                product.Name = productDto.Name;
                product.Description = productDto.Description;
                product.Price = (decimal)productDto.Price;
                product.DiscountPrice = productDto.DiscountPrice;
                product.StockQuantity = productDto.StockQuantity;
                product.ImageUrl = productDto.ImageUrl;
                product.CategoryId = productDto.CategoryId;
                //VendorId = productDto.VendorId;
                product.IsActive = productDto.IsActive;
                product.UpdatedAt = DateTime.UtcNow;

                //Only admin can change vendor
                if (User.IsInRole("Admin"))
                {
                    product.VendorId = productDto.VendorId;
                }

                await _productRepository.UpdateAsync(product);

                TempData["SuccessMessage"] = "Product updated successfully!";

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading updating product");
                TempData["ErrorMessage"] = "Error updating product. Please try again.";

                await PopulateCategoriesViewBag();
                return View(productDto);
            }
        }


        [Authorize(Roles = "Admin,Vendor")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                //Check if user is vendor and owns this product
                if (User.IsInRole("Vendor") && product.VendorId != User.Identity.Name)
                {
                    return Forbid();
                }

                return View(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading delete product form");
                TempData["ErrorMessage"] = "Error loading form. Please try again.";


                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Vendor")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                //Check if user is vendor and owns this product
                if (User.IsInRole("Vendor") && product.VendorId != User.Identity.Name)
                {
                    return Forbid();
                }

                //Soft delete by setting IsActive to false
                product.IsActive = false;
                await _productRepository.UpdateAsync(product);

                TempData["SuccessMessage"] = "Product deleted successfull!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading delete product form");
                TempData["ErrorMessage"] = "Error deleting product. Please try again.";

                return RedirectToAction(nameof(Index));
            }
        }

        private async Task PopulateCategoriesViewBag()
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
        }
    }
}
