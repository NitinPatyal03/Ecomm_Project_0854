using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;
using Ecomm_Project_0854.Models.ViewModels;
using Ecomm_Project_0854.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Nest;
using Stripe;
using Stripe.Checkout;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using Address = Ecomm_Project_0854.Models.Address;

namespace Ecomm_Project_0854.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class CartController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private static bool isEmailSender = false; // Flag to track if IEmailSender is injected
        private readonly IEmailSender _emailSender;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SmsService _smsService;
        private readonly IConfiguration _config;
        public CartController(IUnitOfWork unitOfWork, IEmailSender emailSender, UserManager<IdentityUser> userManager, SmsService smsService, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _emailSender = emailSender;
            _userManager = userManager;
            _smsService = smsService;
            _config = config;
            
        }

        public ShoppingCartVM ShoppingCartVM { get; set; }

        public IActionResult Index()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
            {
                ShoppingCartVM = new ShoppingCartVM()
                {
                    ListCart = new List<ShoppingCart>(),
                    OrderHeader = new OrderHeader()
                };

                return View(ShoppingCartVM);
            }

            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitOfWork.ShoppingCart.GetAll(
                    sc => sc.ApplicationUserId == claim.Value,
                    includeProperties: "Product"
                ),
                OrderHeader = new OrderHeader()
            };

            ShoppingCartVM.OrderHeader.ApplicationUser =
                _unitOfWork.ApplicationUser.FirstOrDefault(u => u.Id == claim.Value);

            ShoppingCartVM.OrderHeader.OrderTotal = 0;

            foreach (var list in ShoppingCartVM.ListCart)
            {

                list.Price = SD.GetPriceBasedOnQuantity(
                    list.Count,
                    list.Product.Price,
                    list.Product.Price50,
                    list.Product.Price100
                );

                ShoppingCartVM.OrderHeader.OrderTotal += (list.Price * list.Count);

                if (!string.IsNullOrEmpty(list.Product.Description) &&
                    list.Product.Description.Length > 100)
                {
                    list.Product.Description =
                        list.Product.Description.Substring(0, 99) + "....";
                }
            }
            ViewBag.TotalInWords = NumberToWords((int)ShoppingCartVM.OrderHeader.OrderTotal) + " dollars only";
            //cart count
            var Count = _unitOfWork.ShoppingCart.GetAll(
                sc => sc.ApplicationUserId == claim.Value
            ).ToList().Count();
            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, Count);

            //Email Confirmation
            if (!isEmailSender)
            {
                ViewBag.EmailMessage = "Email has been sent kindly check your inbox & verify your email";
                ViewBag.EmailCSS = "alert alert-success";
                isEmailSender = false;
            }
            else
            {
                ViewBag.EmailMessage = "Email must be confirm for authorize customer";
                ViewBag.EmailCSS = "alert alert-danger";
            }
            return View(ShoppingCartVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Index")]
        public async Task<IActionResult> IndexPost()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            var user = _unitOfWork.ApplicationUser.FirstOrDefault(au => au.Id == claim.Value);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Email Empty");
            }
            else
            {
                var userId = await _userManager.GetUserIdAsync(user);
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                var callbackUrl = Url.Page(
                    "/Account/ConfirmEmail",
                    pageHandler: null,
                    values: new { area = "Identity", userId = userId, code = code },
                    protocol: Request.Scheme);

                await _emailSender.SendEmailAsync(user.Email, "Confirm your email",
                    $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");
            }

            return RedirectToAction(nameof(Index));
        }
        public IActionResult plus(int id)
        {
            var cart = _unitOfWork.ShoppingCart.Get(id);
            cart.Count += 1;
            _unitOfWork.Save();
            UpdateCartSession();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult minus(int id)
        {
            var cart = _unitOfWork.ShoppingCart.Get(id);
            if (cart.Count == 1)
            {
                cart.Count = 1;
            }
            else
            {
                cart.Count -= 1;
            }
            _unitOfWork.Save();
            UpdateCartSession();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult delete(int id)
        {
            {
                var cart = _unitOfWork.ShoppingCart.Get(id);
                _unitOfWork.ShoppingCart.Remove(cart);
                _unitOfWork.Save();
                UpdateCartSession();
                return RedirectToAction(nameof(Index));

            }
        }
        public IActionResult summary()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            ShoppingCartVM = new ShoppingCartVM()
            {
                ListCart = _unitOfWork.ShoppingCart.GetAll(
                   sc => sc.ApplicationUserId == claim.Value,
                   includeProperties: "Product"
               ),
                OrderHeader = new OrderHeader(),
                AddressList = _unitOfWork.Address
        .GetAll(a => a.UserId == claim.Value)
        .ToList()
            };

            ShoppingCartVM.OrderHeader.ApplicationUser =
                _unitOfWork.ApplicationUser.FirstOrDefault(u => u.Id == claim.Value);

            ShoppingCartVM.OrderHeader.OrderTotal = 0;

            foreach (var list in ShoppingCartVM.ListCart)
            {

                list.Price = SD.GetPriceBasedOnQuantity(
                    list.Count,
                    list.Product.Price,
                    list.Product.Price50,
                    list.Product.Price100
                );

                ShoppingCartVM.OrderHeader.OrderTotal += (list.Price * list.Count);

                if (!string.IsNullOrEmpty(list.Product.Description) &&
                    list.Product.Description.Length > 100)
                {
                    list.Product.Description =
                        list.Product.Description.Substring(0, 99) + "....";
                }
            }
            ViewBag.TotalInWords = NumberToWords((int)ShoppingCartVM.OrderHeader.OrderTotal) + " dollars only";
            ShoppingCartVM.OrderHeader.Name = ShoppingCartVM.OrderHeader.ApplicationUser.Name;
            ShoppingCartVM.OrderHeader.StreetAddress = ShoppingCartVM.OrderHeader.ApplicationUser.StreetAddress;
            ShoppingCartVM.OrderHeader.City = ShoppingCartVM.OrderHeader.ApplicationUser.City;
            ShoppingCartVM.OrderHeader.State = ShoppingCartVM.OrderHeader.ApplicationUser.State;
            ShoppingCartVM.OrderHeader.PostalCode = ShoppingCartVM.OrderHeader.ApplicationUser.PostalCode;
            ShoppingCartVM.OrderHeader.PhoneNumber = ShoppingCartVM.OrderHeader.ApplicationUser.PhoneNumber;
            return View(ShoppingCartVM);

        }
        private void UpdateCartSession()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            if (claim != null)
            {
                var count = _unitOfWork.ShoppingCart
                    .GetAll(u => u.ApplicationUserId == claim.Value)
                    .Sum(u => u.Count);   // ✅ IMPORTANT (real quantity)

                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("summary")]
        public async Task<IActionResult> summaryPost(ShoppingCartVM model, bool SaveAddress, string stripeToken)
        {
            var claim = ((ClaimsIdentity)User.Identity).FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null) return NotFound();

            // ✅ GET USER (EMAIL FROM HERE)
            ApplicationUser user = _unitOfWork.ApplicationUser
    .FirstOrDefault(u => u.Id == claim.Value);

            // Load cart
            ShoppingCartVM = new ShoppingCartVM()
            {
                OrderHeader = model.OrderHeader,
                ListCart = _unitOfWork.ShoppingCart.GetAll(
                    sc => sc.ApplicationUserId == claim.Value,
                    includeProperties: "Product")
            };

            // Calculate total
            foreach (var cart in ShoppingCartVM.ListCart)
            {
                cart.Price = SD.GetPriceBasedOnQuantity(
                    cart.Count, cart.Product.Price,
                    cart.Product.Price50, cart.Product.Price100);

                ShoppingCartVM.OrderHeader.OrderTotal += (cart.Price * cart.Count);
            }

            // Save Order
            ShoppingCartVM.OrderHeader.ApplicationUserId = claim.Value;
            ShoppingCartVM.OrderHeader.OrderDate = DateTime.Now;
            ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusPending;
            ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusPending;

            _unitOfWork.OrderHeader.Add(ShoppingCartVM.OrderHeader);
            _unitOfWork.Save();

            // Save Order Details
            foreach (var item in ShoppingCartVM.ListCart)
            {
                OrderDetail orderDetail = new OrderDetail()
                {
                    OrderHeaderId = ShoppingCartVM.OrderHeader.Id,
                    ProductId = item.ProductId,
                    Count = item.Count,
                    Price = item.Price
                };

                _unitOfWork.OrderDetail.Add(orderDetail);
            }

            _unitOfWork.Save();

            string paymentMethod = Request.Form["paymentMethod"];

            // ================== RAZORPAY ==================
            if (paymentMethod == "razorpay")
            {
                var client = new Razorpay.Api.RazorpayClient("YOUR_KEY", "YOUR_SECRET");

                Dictionary<string, object> options = new Dictionary<string, object>();
                options.Add("amount", (int)(ShoppingCartVM.OrderHeader.OrderTotal * 100));
                options.Add("currency", "INR");
                options.Add("receipt", "order_" + ShoppingCartVM.OrderHeader.Id);

                Razorpay.Api.Order order = client.Order.Create(options); // ✅ FIX

                ShoppingCartVM.OrderHeader.TransactionId = order["id"].ToString();
                _unitOfWork.Save();

                return RedirectToAction("RazorpayPayment",
                    new { id = ShoppingCartVM.OrderHeader.Id });
            }

            // ================== STRIPE ==================
            if (stripeToken != null)
            {
                var options = new ChargeCreateOptions
                {
                    Amount = Convert.ToInt32(ShoppingCartVM.OrderHeader.OrderTotal * 100),
                    Currency = "usd",
                    Description = "Order ID: " + ShoppingCartVM.OrderHeader.Id,
                    Source = stripeToken
                };

                var service = new ChargeService();
                var charge = service.Create(options);

                if (charge.Status.ToLower() == "succeeded")
                {
                    ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusApproved;
                    ShoppingCartVM.OrderHeader.OrderStatus = SD.OrderStatusApproved;
                    ShoppingCartVM.OrderHeader.TransactionId = charge.BalanceTransactionId;

                    _unitOfWork.Save();

                    // ✅ SEND EMAIL USING USER EMAIL
                    await _emailSender.SendEmailAsync(
    user.Email,
    "Order Confirmed",
    $"<h3>Order Confirmed ✅</h3>" +
    $"Order ID: {ShoppingCartVM.OrderHeader.Id}<br/>" +
    $"Total: ₹{ShoppingCartVM.OrderHeader.OrderTotal}<br/>" +
    $"Date: {DateTime.Now:dd-MM-yyyy}"
);
                    // INIT TWILIO
                    TwilioClient.Init(_config["Twilio:AccountSid"], _config["Twilio:AuthToken"]);

                    // SMS
                    await MessageResource.CreateAsync(
                        body: $"Order {ShoppingCartVM.OrderHeader.Id} confirmed",
                        from: new PhoneNumber(_config["Twilio:FromNumber"]),
                        to: new PhoneNumber("+91" + user.PhoneNumber)
                    );

                    // CALL
                    await CallResource.CreateAsync(
                        to: new PhoneNumber("+91" + user.PhoneNumber),
                        from: new PhoneNumber(_config["Twilio:FromNumber"]),
                        twiml: new Twiml($"<Response><Say>Your order is confirmed</Say></Response>")
                    );
                }
                else
                {
                    ShoppingCartVM.OrderHeader.PaymentStatus = SD.PaymentStatusRejected;
                    _unitOfWork.Save();
                }
            }

            var carts = _unitOfWork.ShoppingCart.GetAll(
    u => u.ApplicationUserId == claim.Value).ToList();

            foreach (var cart in carts)
            {
                _unitOfWork.ShoppingCart.Remove(cart);
            }

            _unitOfWork.Save();

            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, 0);

            return RedirectToAction("OrderConfirmation",
                new { id = ShoppingCartVM.OrderHeader.Id });
        }

        public IActionResult OrderHistory()
        {
            var claim = ((ClaimsIdentity)User.Identity)
                .FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
                return RedirectToAction("Index");

            var orders = _unitOfWork.OrderHeader
                .GetAll(u => u.ApplicationUserId == claim.Value)
                .OrderByDescending(u => u.OrderDate);

            return View(orders);
        }

        public IActionResult OrderDetails(int id)
        {
            OrderVM orderVM = new OrderVM()
            {
                OrderHeader = _unitOfWork.OrderHeader.FirstOrDefault(
                    u => u.Id == id,
                    includeProperties: "ApplicationUser"),

                OrderDetails = _unitOfWork.OrderDetail.GetAll(
                    u => u.OrderHeaderId == id,
                    includeProperties: "Product")
            };

            return View(orderVM);
        }

        public IActionResult OrderConfirmation(int id)
        {
            return View(id);
        }

        public IActionResult ReOrder(int id)
        {
            var claim = ((ClaimsIdentity)User.Identity)
                .FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null)
                return RedirectToAction(nameof(Index));

            var orderDetails = _unitOfWork.OrderDetail.GetAll(
                u => u.OrderHeaderId == id);

            foreach (var item in orderDetails)
            {
                var cartFromDb = _unitOfWork.ShoppingCart.FirstOrDefault(
                    u => u.ApplicationUserId == claim.Value &&
                         u.ProductId == item.ProductId);

                if (cartFromDb == null)
                {
                    ShoppingCart cart = new ShoppingCart()
                    {
                        ApplicationUserId = claim.Value,
                        ProductId = item.ProductId,
                        Count = item.Count
                    };

                    _unitOfWork.ShoppingCart.Add(cart);
                }
                else
                {
                    cartFromDb.Count += item.Count;
                }
            }

            _unitOfWork.Save();

            UpdateCartSession();

            TempData["success"] = "Items added to cart successfully.";

            return RedirectToAction(nameof(Index));
        }

        public static string NumberToWords(int number)
        {
            if (number == 0) return "zero";

            string words = "";

            if ((number / 1000) > 0)
            {
                words += NumberToWords(number / 1000) + " thousand ";
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                words += NumberToWords(number / 100) + " hundred ";
                number %= 100;
            }

            if (number > 0)
            {
                string[] units = { "zero","one","two","three","four","five","six","seven","eight","nine",
            "ten","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen" };

                string[] tens = { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

                if (number < 20)
                    words += units[number];
                else
                {
                    words += tens[number / 10];
                    if (number % 10 > 0)
                        words += "-" + units[number % 10];
                }
            }

            return words.Trim();
        }
    }
}