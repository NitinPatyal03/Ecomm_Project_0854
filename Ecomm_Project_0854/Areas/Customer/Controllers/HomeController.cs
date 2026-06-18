using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;
using Ecomm_Project_0854.Models.ViewModels;
using Ecomm_Project_0854.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
namespace Ecomm_Project_0854.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            if (claim != null)
            {
                var count = _unitOfWork.ShoppingCart
                    .GetAll(sc => sc.ApplicationUserId == claim.Value)
                    .Sum(sc => sc.Count);

                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            }

            var productList = _unitOfWork.Product.GetAll();
            return View(productList);
        }
        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Details(int id)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            if (claim != null)
            {
                var count = _unitOfWork.ShoppingCart
                    .GetAll(sc => sc.ApplicationUserId == claim.Value)
                    .Sum(sc => sc.Count);   // FIXED

                HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);
            }

            var productInDb = _unitOfWork.Product
                .FirstOrDefault(p => p.Id == id, includeProperties: "Category,CoverType");

            if (productInDb == null) return NotFound();

            var ShoppingCart = new ShoppingCart()
            {
                Product = productInDb,
                ProductId = id,
                Count = 1   // recommended default
            };

            return View(ShoppingCart);
        }
        [HttpPost]
        [Authorize]
        public IActionResult Details(ShoppingCart shoppingCart)
        {
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claim = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null) return NotFound();

            shoppingCart.Id = 0; // important
            shoppingCart.ApplicationUserId = claim.Value;

            var cartFromDb = _unitOfWork.ShoppingCart.FirstOrDefault(
                sc => sc.ApplicationUserId == claim.Value &&
                      sc.ProductId == shoppingCart.ProductId);

            if (cartFromDb == null)
            {
                if (shoppingCart.Count <= 0) shoppingCart.Count = 1;
                _unitOfWork.ShoppingCart.Add(shoppingCart);
            }
            else
            {
                cartFromDb.Count += shoppingCart.Count;
            }

            _unitOfWork.Save();

            // update cart badge (TOTAL quantity)
            var count = _unitOfWork.ShoppingCart
                .GetAll(sc => sc.ApplicationUserId == claim.Value)
                .Sum(sc => sc.Count);

            HttpContext.Session.SetInt32(SD.Ss_CartSessionCount, count);

            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}