using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;
using Ecomm_Project_0854.Models.ViewModels;
using Ecomm_Project_0854.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using Microsoft.Extensions.Configuration;

namespace Ecomm_Project_0854.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize]
    public class GroupOrderController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public GroupOrderController(
        IUnitOfWork unitOfWork,
        IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }


        public IActionResult Index()
        {
            var userId =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            var myCarts = _unitOfWork.GroupOrder
                .GetAll(x => x.HostUserId == userId)
                .ToList();

            var sharedCartIds =
                _unitOfWork.GroupOrderMember
                .GetAll(x => x.UserId == userId)
                .Select(x => x.GroupOrderId)
                .ToList();

            var sharedCarts =
                _unitOfWork.GroupOrder
                .GetAll(x =>
                    sharedCartIds.Contains(x.Id) &&
                    x.HostUserId != userId)
                .ToList();

            ViewBag.SharedCarts = sharedCarts;

            return View(myCarts);
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(string groupName)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            GroupOrder group = new GroupOrder()
            {
                GroupName = groupName,
                HostUserId = userId,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _unitOfWork.GroupOrder.Add(group);
            _unitOfWork.Save();

            _unitOfWork.GroupOrderMember.Add(
                new GroupOrderMember
                {
                    GroupOrderId = group.Id,
                    UserId = userId,
                    JoinedDate = DateTime.Now
                });

            _unitOfWork.Save();

            return RedirectToAction(
                nameof(Dashboard),
                new { id = group.Id });
        }

        public IActionResult RemoveMember(
    int groupId,
    string userId)
        {
            var member =
                _unitOfWork.GroupOrderMember
                .FirstOrDefault(x =>
                    x.GroupOrderId == groupId &&
                    x.UserId == userId);

            if (member != null)
            {
                _unitOfWork.GroupOrderMember
                    .Remove(member);

                _unitOfWork.Save();
            }

            return RedirectToAction(
                nameof(Dashboard),
                new { id = groupId });
        }

        [HttpGet]
        public JsonResult SearchUsers(string term)
        {
            var users = _unitOfWork.ApplicationUser
                .GetAll()
                .Where(u => u.Email.Contains(term))
                .Select(u => new
                {
                    id = u.Id,
                    email = u.Email,
                    name = u.Name
                })
                .Take(10)
                .ToList();

            return Json(users);
        }

        public IActionResult Details(int id)
        {
            var group = _unitOfWork.GroupOrder.Get(id);

            return View(group);
        }

        public IActionResult MyInvitations()
        {
            var userId =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            var invitations =
                _unitOfWork.SharedCartInvitation
                .GetAll(x =>
                    x.UserId == userId &&
                    !x.IsAccepted &&
                    !x.IsRejected);

            return View(invitations);
        }
        public IActionResult AcceptInvitation(int id)
        {
            var invite =
                _unitOfWork.SharedCartInvitation.Get(id);

            if (invite == null)
                return NotFound();

            var currentUser =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (invite.UserId != currentUser)
            {
                return Unauthorized();
            }

            bool alreadyMember =
                _unitOfWork.GroupOrderMember
                .GetAll(x =>
                    x.GroupOrderId == invite.GroupOrderId &&
                    x.UserId == invite.UserId)
                .Any();

            if (!alreadyMember)
            {
                _unitOfWork.GroupOrderMember.Add(
                    new GroupOrderMember
                    {
                        GroupOrderId = invite.GroupOrderId,
                        UserId = invite.UserId,
                        JoinedDate = DateTime.Now
                    });
            }

            invite.IsAccepted = true;

            _unitOfWork.SharedCartInvitation.Update(invite);

            _unitOfWork.Save();

            TempData["success"] =
                "Invitation Accepted";

            return RedirectToAction(
                nameof(MyInvitations));
        }
        public IActionResult RejectInvitation(int id)
        {
            var invite =
                _unitOfWork.SharedCartInvitation.Get(id);

            if (invite == null)
                return NotFound();

            invite.IsRejected = true;

            _unitOfWork.SharedCartInvitation.Update(invite);

            _unitOfWork.Save();

            TempData["success"] =
                "Invitation Rejected";

            return RedirectToAction(
                nameof(MyInvitations));
        }

        public IActionResult Dashboard(int id)
        {
            // Get Group
            var group = _unitOfWork.GroupOrder.Get(id);

            // Get Members
            var members = _unitOfWork.GroupOrderMember
                .GetAll(x => x.GroupOrderId == id)
                .ToList();

            // Get Products Added To Group
            var groupItems = _unitOfWork.GroupCartItem
     .GetAll(
         x => x.GroupOrderId == id,
         includeProperties: "Product");

            ViewBag.GroupItems = groupItems;

            // Get Member Details
            List<ApplicationUser> memberUsers = new();

            foreach (var member in members)
            {
                var user = _unitOfWork.ApplicationUser
                    .FirstOrDefault(x => x.Id == member.UserId);

                if (user != null)
                {
                    memberUsers.Add(user);
                }
            }

            ViewBag.Members = memberUsers;

            return View(group);
        }

        

        public IActionResult InviteMember(int id)
        {
            ViewBag.GroupId = id;
            return View();
        }

        [HttpPost]
        public IActionResult InviteMember(
    int groupId,
    string email)
        {
            var user = _unitOfWork.ApplicationUser
                .FirstOrDefault(
                    u => u.Email == email);

            if (user == null)
            {
                TempData["error"] =
                    "User not found";

                return RedirectToAction(
                    nameof(Dashboard),
                    new { id = groupId });
            }

            bool alreadyMember =
                _unitOfWork.GroupOrderMember
                .GetAll(x =>
                    x.GroupOrderId == groupId &&
                    x.UserId == user.Id)
                .Any();

            if (alreadyMember)
            {
                TempData["error"] =
                    "User is already a member.";

                return RedirectToAction(
                    nameof(Dashboard),
                    new { id = groupId });
            }

            bool invitationExists =
                _unitOfWork.SharedCartInvitation
                .GetAll(x =>
                    x.GroupOrderId == groupId &&
                    x.UserId == user.Id &&
                    !x.IsAccepted &&
                    !x.IsRejected)
                .Any();

            if (invitationExists)
            {
                TempData["error"] =
                    "Invitation already sent.";

                return RedirectToAction(
                    nameof(Dashboard),
                    new { id = groupId });
            }

            SharedCartInvitation invitation =
                new SharedCartInvitation()
                {
                    GroupOrderId = groupId,
                    UserId = user.Id,
                    SentDate = DateTime.Now,
                    IsAccepted = false,
                    IsRejected = false
                };

            _unitOfWork.SharedCartInvitation.Add(invitation);

            _unitOfWork.Save();

            if (!string.IsNullOrEmpty(user.PhoneNumber))
            {
                try
                {
                    var inviteLink = Url.Action(
                        "AcceptInvitation",
                        "GroupOrder",
                        new
                        {
                            area = "Customer",
                            id = invitation.Id
                        },
                        Request.Scheme);

                    TempData["success"] = "Reached SMS Block";

                    TwilioClient.Init(
                        _configuration["Twilio:AccountSid"],
                        _configuration["Twilio:AuthToken"]);

                    MessageResource.Create(
                        body:
                        $"Ecomm Shared Cart Invitation\n\n" +
                        $"You have been invited to join a Shared Cart.\n\n" +
                        $"Accept Invitation:\n{inviteLink}",

                        from: new PhoneNumber(
                            _configuration["Twilio:FromNumber"]),

                        to: new PhoneNumber(
                            user.PhoneNumber)
                    );
                }
                catch (Exception ex)
                {
                    TempData["error"] = ex.Message;

                    return RedirectToAction(
                        nameof(Dashboard),
                        new { id = groupId });
                }
            }

            TempData["success"] =
                "Invitation Sent Successfully";

            return RedirectToAction(
                nameof(Dashboard),
                new { id = groupId });
        }

        public IActionResult SelectProduct(int id)
        {
            ViewBag.GroupId = id;

            var products = _unitOfWork.Product.GetAll();

            return View(products);
        }
        public IActionResult AddToGroup(
    int groupId,
    int productId)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var item = _unitOfWork.GroupCartItem
                .FirstOrDefault(x =>
                    x.GroupOrderId == groupId &&
                    x.ProductId == productId &&
                    x.UserId == userId);

            if (item == null)
            {
                GroupCartItem cart =
                    new GroupCartItem()
                    {
                        GroupOrderId = groupId,
                        ProductId = productId,
                        UserId = userId,
                        Count = 1
                    };

                _unitOfWork.GroupCartItem.Add(cart);
            }
            else
            {
                item.Count += 1;
            }

            _unitOfWork.Save();

            return RedirectToAction(
                "Dashboard",
                new { id = groupId });
        }

        public IActionResult CheckoutGroup(int id)
        {
            var group = _unitOfWork.GroupOrder.Get(id);

            if (group == null)
                return NotFound();

            var currentUser =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (group.HostUserId != currentUser)
                return Unauthorized();

            var items = _unitOfWork.GroupCartItem
                .GetAll(
                    x => x.GroupOrderId == id,
                    includeProperties: "Product");

            ViewBag.Items = items;

            return View(group);
        }


        [HttpPost]
        public IActionResult PlaceGroupOrder(int groupId)
        {
            var group =
                _unitOfWork.GroupOrder.Get(groupId);

            if (group == null)
                return NotFound();

            var currentUser =
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier);

            if (group.HostUserId != currentUser)
                return Unauthorized();

            var groupItems =
                _unitOfWork.GroupCartItem
                .GetAll(
                    x => x.GroupOrderId == groupId,
                    includeProperties: "Product")
                .ToList();

            var host =
                _unitOfWork.ApplicationUser
                .FirstOrDefault(
                    u => u.Id == group.HostUserId);

            if (host == null)
                return NotFound();

            double total = 0;

            foreach (var item in groupItems)
            {
                total += item.Product.Price * item.Count;
            }

            OrderHeader orderHeader =
                new OrderHeader()
                {
                    ApplicationUserId = host.Id,

                    Name = host.Name,
                    StreetAddress = host.StreetAddress,
                    City = host.City,
                    State = host.State,
                    PostalCode = host.PostalCode,
                    PhoneNumber = host.PhoneNumber,

                    OrderTotal = total,

                    OrderDate = DateTime.Now,
                    OrderStatus = SD.OrderStatusPending,
                    PaymentStatus = SD.PaymentStatusPending
                };

            _unitOfWork.OrderHeader.Add(orderHeader);
            _unitOfWork.Save();

            foreach (var item in groupItems)
            {
                _unitOfWork.OrderDetail.Add(
                    new OrderDetail
                    {
                        OrderHeaderId = orderHeader.Id,
                        ProductId = item.ProductId,
                        Count = item.Count,
                        Price = item.Product.Price
                    });
            }

            _unitOfWork.Save();

            foreach (var item in groupItems)
            {
                _unitOfWork.GroupCartItem.Remove(item);
            }

            _unitOfWork.Save();

            group.IsActive = false;
            _unitOfWork.Save();

            TempData["success"] =
                "Shared Cart Order Created Successfully";

            return RedirectToAction(
                "OrderConfirmation",
                "Cart",
                new { id = orderHeader.Id });
        }




    }
}
