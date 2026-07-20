using Enes_eTicaret.Business.Abstract;
using Enes_eTicaret.Business.Exceptions;
using Enes_eTicaret.Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Enes_eTicaret.Web.Controllers;

[AllowAnonymous]
public class OdemeController : Controller
{
    private readonly ISepetService _sepetService;
    private readonly IOrderService _orderService;

    public OdemeController(ISepetService sepetService, IOrderService orderService)
    {
        _sepetService = sepetService;
        _orderService = orderService;
    }

    private int? GetUserId()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            var idString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idString, out int id))
                return id;
        }
        return null;
    }

    // GET /Odeme/Basla
    [HttpGet]
    public IActionResult Basla()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction(nameof(Checkout));
        }
        return View("LoginOrGuest");
    }

    // GET /Odeme/Checkout
    [HttpGet]
    public async Task<IActionResult> Checkout()
    {
        var sepet = await _sepetService.GetCartAsync(GetUserId());
        if (sepet == null || !sepet.SepetItemleri.Any())
            return RedirectToAction("Index", "Sepet");

        if (User.Identity?.IsAuthenticated == true && GetUserId() is int userId)
        {
            // IdentityUserManager üzerinden AppUser'ı çekip bilgileri dolduralım
            var userManager = HttpContext.RequestServices.GetService(typeof(Microsoft.AspNetCore.Identity.UserManager<AppUser>)) as Microsoft.AspNetCore.Identity.UserManager<AppUser>;
            if (userManager != null)
            {
                var user = await userManager.FindByIdAsync(userId.ToString());
                if (user != null)
                {
                    ViewBag.Email = user.Email ?? "";
                    ViewBag.Name = user.FirstName ?? "";
                    ViewBag.Surname = user.LastName ?? "";
                    ViewBag.Phone = user.PhoneNumber ?? "";
                    ViewBag.City = user.City ?? "";
                    ViewBag.Address = user.Address ?? "";
                }
            }
        }

        return View(sepet);
    }

    // POST /Odeme/Checkout
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(
        string firstName, string lastName, string email,
        string phone, string address, string city)
    {
        var sepet = await _sepetService.GetCartAsync(GetUserId());
        if (sepet == null || !sepet.SepetItemleri.Any())
            return RedirectToAction("Index", "Sepet");

        TempData["FirstName"] = firstName;
        TempData["LastName"] = lastName;
        TempData["Email"] = email;
        TempData["Phone"] = phone;
        TempData["Address"] = address;
        TempData["City"] = city;

        return RedirectToAction(nameof(OdemeSayfasi));
    }

    // GET /Odeme/Odeme
    [HttpGet("Odeme/Odeme")]
    public async Task<IActionResult> OdemeSayfasi()
    {
        if (TempData["FirstName"] == null)
            return RedirectToAction(nameof(Checkout));

        TempData.Keep();

        var sepet = await _sepetService.GetCartAsync(GetUserId());
        if (sepet == null || !sepet.SepetItemleri.Any())
            return RedirectToAction("Index", "Sepet");

        return View(sepet);
    }

    // POST /Odeme/Tamamla
    [HttpPost("Odeme/Tamamla")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Tamamla(string cardNumber, string cardName, string expiry, string cvv)
    {
        if (string.IsNullOrWhiteSpace(cardNumber) || cardNumber.Replace(" ", "").Length < 16)
        {
            TempData.Keep();
            TempData["PaymentError"] = "Kart numarası geçersiz.";
            return RedirectToAction(nameof(OdemeSayfasi));
        }

        var sepet = await _sepetService.GetCartAsync(GetUserId());
        if (sepet == null || !sepet.SepetItemleri.Any())
            return RedirectToAction("Index", "Sepet");

        var order = new Order
        {
            FirstName = TempData["FirstName"]?.ToString() ?? "",
            LastName = TempData["LastName"]?.ToString() ?? "",
            Email = TempData["Email"]?.ToString() ?? "",
            Phone = TempData["Phone"]?.ToString() ?? "",
            Address = TempData["Address"]?.ToString() ?? "",
            City = TempData["City"]?.ToString() ?? "",
            Status = OrderStatus.Pending,
            PaymentTransactionId = $"DUMMY-{Guid.NewGuid():N}".Substring(0, 20).ToUpper(),
            TotalAmount = sepet.SepetItemleri.Sum(i => (decimal)i.Miktar * i.Urun.Fiyat),
            OrderItems = sepet.SepetItemleri.Select(i => new OrderItem
            {
                UrunId = i.UrunId,
                Quantity = i.Miktar,
                UnitPrice = i.Urun.Fiyat
            }).ToList()
        };

        if (GetUserId() is int userId)
            order.AppUserId = userId;

        Order createdOrder;
        try
        {
            createdOrder = await _orderService.CreateAsync(order);
        }
        catch (StockValidationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction("Index", "Sepet");
        }

        await _sepetService.ClearCartAsync(GetUserId());

        return RedirectToAction(nameof(Onay), new { orderNumber = createdOrder.OrderNumber });
    }

    // GET /Odeme/Onay
    [HttpGet]
    public async Task<IActionResult> Onay(string orderNumber)
    {
        if (string.IsNullOrWhiteSpace(orderNumber))
            return RedirectToAction("Index", "Home");

        var orders = await _orderService.GetAllAsync();
        var order = orders.FirstOrDefault(o => o.OrderNumber == orderNumber);
        if (order == null)
            return RedirectToAction("Index", "Home");

        return View(order);
    }
}
