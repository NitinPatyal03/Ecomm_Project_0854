using Ecomm_Project_0854.DataAccess.Data.Repository.IRepository;
using Ecomm_Project_0854.Models;
using Ecomm_Project_0854.Models.ViewModels;
using Ecomm_Project_0854.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ecomm_Project_0854.Areas.Admin.Controllers 
{
    [Area("Admin")]
    [Authorize(Roles = (SD.Role_Admin + "," + SD.Role_Employee))]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _webhostEnvironment;
        public ProductController(IUnitOfWork unitOfWork, IWebHostEnvironment webhostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webhostEnvironment = webhostEnvironment;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Upsert(int? id)
        {
            ProductVM productVM = new ProductVM()
            {
                Product = new Product(),

                CategoryList = _unitOfWork.Category.GetAll().Select(cl => new SelectListItem
                {
                    Text = cl.Name,
                    Value = cl.Id.ToString()
                }),

                CoverTypeList = _unitOfWork.CoverType.GetAll().Select(cl => new SelectListItem
                {
                    Text = cl.Name,
                    Value = cl.Id.ToString()
                })
            };

            if (id == null || id == 0)
            {
                return View(productVM);
            }

            productVM.Product = _unitOfWork.Product.Get(id.GetValueOrDefault());

            if (productVM.Product == null)
            {
                return NotFound();
            }

            return View(productVM);
        }
        [HttpPost]
        public IActionResult Upsert(ProductVM productVM)
        {
            if (ModelState.IsValid)
            {
                var webRootPath = _webhostEnvironment.WebRootPath;
                var files = HttpContext.Request.Form.Files;

                if (files.Count() > 0)
                {
                    var fileName = Guid.NewGuid().ToString();
                    var extension = Path.GetExtension(files[0].FileName);
                    var uploads = Path.Combine(webRootPath, @"images\products");

                    if (productVM.Product.Id != 0)
                    {
                        var imageExists = _unitOfWork.Product.Get(productVM.Product.Id).ImageUrl;

                        if (imageExists != null)
                        {
                            var oldImagePath = Path.Combine(webRootPath, imageExists.TrimStart('\\'));
                            if (System.IO.File.Exists(oldImagePath))
                            {
                                System.IO.File.Delete(oldImagePath);
                            }
                        }
                    }

                    using (var fileStream = new FileStream(Path.Combine(uploads, fileName + extension), FileMode.Create))
                    {
                        files[0].CopyTo(fileStream);
                    }

                    productVM.Product.ImageUrl = @"\images\products\" + fileName + extension;
                }
                else
                {
                    if (productVM.Product.Id != 0)
                    {
                        productVM.Product.ImageUrl = _unitOfWork.Product.Get(productVM.Product.Id).ImageUrl;
                    }
                }

                
                if (productVM.Product.Id == 0)
                    _unitOfWork.Product.Add(productVM.Product);
                else
                    _unitOfWork.Product.Update(productVM.Product);

                _unitOfWork.Save();

                return RedirectToAction(nameof(Index));
            }

            
            productVM.CategoryList = _unitOfWork.Category.GetAll().Select(cl => new SelectListItem
            {
                Text = cl.Name,
                Value = cl.Id.ToString()
            });

            productVM.CoverTypeList = _unitOfWork.CoverType.GetAll().Select(cl => new SelectListItem
            {
                Text = cl.Name,
                Value = cl.Id.ToString()
            });
            if (productVM.Product.Id != 0)
            {
                productVM.Product = _unitOfWork.Product.Get(productVM.Product.Id);
                if (productVM.Product == null)
                {
                    return NotFound();
                }
            }

            return View(productVM);
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitOfWork.Product.GetAll() });
        }
        [HttpDelete]
        public IActionResult Delete(int id) 
        { 
            var productInDb =_unitOfWork.Product.Get(id);
            if (productInDb == null)
            {
                return Json(new { success = false, message = "Error while deleting" });
            }
            //image delete
            var webRootPath = _webhostEnvironment.WebRootPath;
            var imagePath = Path.Combine(webRootPath, productInDb.ImageUrl.TrimStart('\\'));
            if (System.IO.File.Exists(imagePath))   
            {
                System.IO.File.Delete(imagePath);
            }
            //remove from database
            _unitOfWork.Product.Remove(productInDb);
            _unitOfWork.Save();
            return Json(new { success = true, message = "Delete successful" });
        }
        #endregion
    }
}
