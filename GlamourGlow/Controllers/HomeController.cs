using System.Diagnostics;
using System.Security.Claims;
using GlamourGlow.Constants;
using Microsoft.AspNetCore.Authorization;
using GlamourGlow.Models;
using GlamourGlow.Services.Interfaces;
using GlamourGlow.ViewModels.Home;
using Microsoft.AspNetCore.Mvc;

namespace GlamourGlow.Controllers;

public class HomeController : Controller
{
    private readonly IStorefrontService _storefrontService;
    private readonly ICartService _cartService;
    private readonly IWishlistService _wishlistService;
    private readonly IProfileService _profileService;

    public HomeController(
        IStorefrontService storefrontService,
        ICartService cartService,
        IWishlistService wishlistService,
        IProfileService profileService)
    {
        _storefrontService = storefrontService;
        _cartService = cartService;
        _wishlistService = wishlistService;
        _profileService = profileService;
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userId, out var currentUserId))
        {
            throw new InvalidOperationException("The current request requires an authenticated user.");
        }

        return currentUserId;
    }

    // ── HOME PAGE ── shows categories + bestsellers from DB
    public async Task<IActionResult> Index()
    {
        return View(await _storefrontService.GetHomePageAsync());
    }

    // ── SHOP PAGE ── shows all products from DB
    public async Task<IActionResult> Shop(string? category, string? sort)
    {
        return View(await _storefrontService.GetShopPageAsync(category, sort));
    }

    public IActionResult About()
    {
        return View();
    }

    // ── CONTACT ── GET shows form, POST saves message to DB
    [HttpGet]
    public IActionResult Contact()
    {
        return View(new ContactFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contact(ContactFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _storefrontService.SendContactMessageAsync(model);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            return View(model);
        }

        TempData["ContactSuccess"] = "Thank you for your message! We'll get back to you soon 💖";
        return RedirectToAction(nameof(Contact));
    }

    public IActionResult Faq()
    {
        return View();
    }

    // ── PRODUCT DETAIL ── loads single product from DB
    public async Task<IActionResult> Product(string? slug)
    {
        if (string.IsNullOrWhiteSpace(slug))
        {
            return NotFound();
        }

        var productPage = await _storefrontService.GetProductPageAsync(slug);
        if (productPage == null)
        {
            return NotFound();
        }

        return View(productPage);
    }

    // ── CART ── loads cart items from DB for current user
    [Authorize]
    public async Task<IActionResult> Cart()
    {
        var cartPage = await _cartService.GetCartPageAsync(GetUserId(), TempData.Peek("AppliedCouponCode") as string);
        if (string.IsNullOrWhiteSpace(cartPage.AppliedCouponCode))
        {
            TempData.Remove("AppliedCouponCode");
        }

        return View(cartPage);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToCart(string productSlug, int quantity = 1, string? shade = null)
    {
        var result = await _cartService.AddAsync(GetUserId(), productSlug, quantity, shade);
        if (!result.Succeeded)
        {
            TempData["CartError"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromCart(string productSlug)
    {
        var result = await _cartService.RemoveAsync(GetUserId(), productSlug);
        if (!result.Succeeded)
        {
            TempData["CartError"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Cart));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCartQuantity(string productSlug, int quantity)
    {
        var result = await _cartService.UpdateQuantityAsync(GetUserId(), productSlug, quantity);
        if (!result.Succeeded)
        {
            TempData["CartError"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Cart));
    }

    // ── PLACE ORDER ── converts cart to a real order in DB
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PlaceOrder()
    {
        var result = await _cartService.PlaceOrderAsync(GetUserId(), TempData.Peek("AppliedCouponCode") as string);
        if (!result.Succeeded)
        {
            TempData["OrderError"] = result.ErrorMessage;
            return RedirectToAction(nameof(Cart));
        }

        TempData.Remove("AppliedCouponCode");
        TempData["OrderSuccess"] = "Comanda a fost plasată cu succes! 🎉";
        return RedirectToAction(nameof(Profile));
    }

    // ── WISHLIST ── loads wishlist items from DB
    [Authorize]
    public async Task<IActionResult> Wishlist()
    {
        return View(await _wishlistService.GetWishlistAsync(GetUserId()));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToWishlist(string productSlug)
    {
        var result = await _wishlistService.AddAsync(GetUserId(), productSlug);
        if (!result.Succeeded)
        {
            TempData["WishlistError"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Wishlist));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromWishlist(string productSlug)
    {
        var result = await _wishlistService.RemoveAsync(GetUserId(), productSlug);
        if (!result.Succeeded)
        {
            TempData["WishlistError"] = result.ErrorMessage;
        }

        return RedirectToAction(nameof(Wishlist));
    }

    // ── PROFILE ── loads user data, orders from DB
    [Authorize(Roles = $"{AppRoles.Customer},{AppRoles.Admin}")]
    public async Task<IActionResult> Profile()
    {
        var profilePage = await _profileService.GetProfilePageAsync(GetUserId());
        if (profilePage == null)
        {
            return RedirectToAction("Login", "Account");
        }

        return View(profilePage);
    }

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Customer},{AppRoles.Admin}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProfile(ProfilePageViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var profilePage = await _profileService.GetProfilePageAsync(GetUserId());
            if (profilePage != null)
            {
                model.MemberTier = profilePage.MemberTier;
                model.RewardPoints = profilePage.RewardPoints;
                model.Orders = profilePage.Orders;
                model.ProfileImageUrl = profilePage.ProfileImageUrl;
            }

            return View(nameof(Profile), model);
        }

        var result = await _profileService.UpdateAsync(GetUserId(), model);
        if (!result.Succeeded)
        {
            TempData["ProfileError"] = result.ErrorMessage;
        }
        else
        {
            TempData["ProfileSuccess"] = "Profile updated! 💖";
        }

        return RedirectToAction(nameof(Profile));
    }

    // ── APPLY COUPON ── validates coupon from DB
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApplyCoupon(string code)
    {
        var result = await _cartService.ApplyCouponAsync(GetUserId(), code);

        if (result.Succeeded)
        {
            TempData["AppliedCouponCode"] = result.CouponCode;
            TempData["CouponMessage"] = result.Message;
        }
        else
        {
            TempData.Remove("AppliedCouponCode");
            TempData["CouponError"] = result.Message;
        }

        return RedirectToAction(nameof(Cart));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
