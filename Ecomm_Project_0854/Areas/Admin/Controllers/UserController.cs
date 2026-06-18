using Ecomm_Project_0854.Data;
using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;
using Ecomm_Project_0854.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecomm_Project_0854.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles =(SD.Role_Admin))]
    public class UserController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ApplicationDbContext _context;

        public UserController(IUnitOfWork unitOfWork, ApplicationDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            var userList = (from user in _context.ApplicationUsers
                            join userRole in _context.UserRoles
                                on user.Id equals userRole.UserId
                            join role in _context.Roles
                                on userRole.RoleId equals role.Id
                            where role.Name != SD.Role_Admin
                            select new
                            {
                                id = user.Id,
                                name = user.Name,
                                email = user.Email,
                                phoneNumber = user.PhoneNumber,
                                role = role.Name,
                                company = new   // ✅ FIX HERE
                                {
                                    name = user.CompanyId == null
                                        ? ""
                                        : _unitOfWork.Company.Get((int)user.CompanyId).Name
                                },
                                lockoutEnd = user.LockoutEnd
                            }).ToList();

            return Json(new { data = userList });
        }
        [HttpPost]
        public IActionResult LockUnlock([FromBody] string id)
        {
            bool isLocked = false;
            var userInDb = _unitOfWork.ApplicationUser.FirstOrDefault(u => u.Id == id);
            if (userInDb == null)
            {
                return Json(new { success = false, message = "Something went wrong while lock and unlock user !!" });
            }
            if (userInDb != null && userInDb.LockoutEnd > DateTime.Now)
            {
                userInDb.LockoutEnd = DateTime.Now;
                isLocked = false;
            }
            else
            {
                userInDb.LockoutEnd = DateTime.Now.AddYears(100);
                isLocked = true;
            }
            _context.SaveChanges();
            return Json(new { success = true, message = isLocked == true ? "User Locked Successfully" : "User Unlocked Successfully" });
        }
        #endregion
    }
}

