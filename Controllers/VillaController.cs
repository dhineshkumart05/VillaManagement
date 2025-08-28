using Microsoft.AspNetCore.Mvc;
using VillaManagement.Application.Common.Interfaces;
using VillaManagement.Domain.Entities;
using VillaManagement.Infrastructure.Data;

namespace VillaManagement.Controllers
{
    public class VillaController : Controller
    {
        // Old Code
        //private readonly ApplicationDbContext _db;

        //public VillaController(ApplicationDbContext db)
        //{
        //    _db = db;
        //}
        //public IActionResult Index()
        //{
        //    var Villas = _db.Villas.ToList();
        //    return View(Villas);
        //}

        //public IActionResult Create()
        //{
        //    return View();
        //}

        //[HttpPost]
        //public IActionResult Create(Villa obj)
        //{
        //    if(obj.Name == obj.Description)
        //    {
        //        ModelState.AddModelError("Description", "The Description is Cannot exactly match with Name");
        //    }

        //    if (ModelState.IsValid)
        //    {
        //    _db.Villas.Add(obj);
        //    _db.SaveChanges();
        //        TempData["success"] = "The Villa Has Created SuccessFully";

        //        return RedirectToAction("Index", "Villa");
        //    }
        //    return View();
        //}

        //public IActionResult Update(int VillaId)
        //{
        //    Villa? obj = _db.Villas.FirstOrDefault(x => x.Id == VillaId);

        //    // Here We want Find Exact Id That Time use Find
        //    //Villa? obj1 = _db.Villas.Find(VillaId);

        //    // If We Get The Villas into List Then use This case
        //    //var VillaList = _db.Villas.Where(u=> u.Id == VillaId).ToList(); 

        //    if (obj == null) { 
        //        TempData["error"] = "The Villa Updation Has Failure";
        //        return RedirectToAction("Error","Home");
        //    }

        //    return View(obj);
        //}

        //[HttpPost]
        //public IActionResult Update(Villa obj)
        //{

        //    if (ModelState.IsValid && obj.Id >0)
        //    {
        //        _db.Villas.Update(obj);
        //        _db.SaveChanges();
        //        TempData["success"] = "The Villa Has Updated SuccessFully";
        //        return RedirectToAction("Index", "Villa");
        //    }
        //    return View();
        //}


        //public IActionResult Delete(int VillaId) {


        //    Villa? obj = _db.Villas.FirstOrDefault(x => x.Id == VillaId);
        //    if (obj == null)
        //    {
        //        TempData["error"] = "The Villa Deletion Has Failure";
        //        return RedirectToAction("Error","Home");
        //    }
        //    _db.Remove(obj);
        //    _db.SaveChanges();
        //    TempData["success"] = "The Villa Has Deleted SuccessFully";
        //    return RedirectToAction("Index", "Villa");
        //}

        // New Code
        //private readonly IVillaRepository _VillaRepo;

        private readonly IUnitOfWork _unitOfWork;

        private readonly IWebHostEnvironment _webHostEnvironment;
        public VillaController(IUnitOfWork unitOfWork, IWebHostEnvironment webHostEnvironment)
        {
            _unitOfWork = unitOfWork;
            _webHostEnvironment = webHostEnvironment;
        }
        public IActionResult Index()
        {
            var Villas = _unitOfWork.Villa.GetAll();
            return View(Villas);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Villa obj)
        {
            if (obj.Name == obj.Description)
            {
                ModelState.AddModelError("Description", "The Description is Cannot exactly match with Name");
            }

            if (ModelState.IsValid)
            {

                if(obj.Image != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(obj.Image.FileName);
                    string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, @"images/VillaImage");

                   using var fileStream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create);
                    obj.Image.CopyTo(fileStream);
                    obj.ImageUrl = @"\images\VillaImage\" + fileName;
                }
                else
                {
                     // If No Image Uploded Then We will use Default Image
                    obj.ImageUrl = "https://placehold.co/600x400";
                }


                _unitOfWork.Villa.Add(obj);
                _unitOfWork.Save();
                TempData["success"] = "The Villa Has Created SuccessFully";

                return RedirectToAction("Index", "Villa");
            }
            return View();
        }

        public IActionResult Update(int VillaId)
        {
            Villa? obj = _unitOfWork.Villa.Get(x => x.Id == VillaId);

            // Here We want Find Exact Id That Time use Find
            //Villa? obj1 = _db.Villas.Find(VillaId);

            // If We Get The Villas into List Then use This case
            //var VillaList = _db.Villas.Where(u=> u.Id == VillaId).ToList(); 

            if (obj == null)
            {
                TempData["error"] = "The Villa Updation Has Failure";
                return RedirectToAction("Error", "Home");
            }

            return View(obj);
        }

        [HttpPost]
        public IActionResult Update(Villa obj)
        {
            if (ModelState.IsValid && obj.Id > 0)
            {

                if (obj.Image != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(obj.Image.FileName);
                    string imagePath = Path.Combine(_webHostEnvironment.WebRootPath, @"images/VillaImage");


                    if (! string.IsNullOrEmpty(obj.ImageUrl))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, obj.ImageUrl.TrimStart('\\')); 
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    using var fileStream = new FileStream(Path.Combine(imagePath, fileName), FileMode.Create);
                    obj.Image.CopyTo(fileStream);
                    obj.ImageUrl = @"\images\VillaImage\" + fileName;
                }
             

                _unitOfWork.Villa.Update(obj);
                _unitOfWork.Save();
                TempData["success"] = "The Villa Has Updated SuccessFully";
                return RedirectToAction("Index", "Villa");
            }
            return View();
        }


        public IActionResult Delete(int VillaId)
        {
            Villa? obj = _unitOfWork.Villa.Get(x => x.Id == VillaId);
            if (obj == null)
            {
                TempData["error"] = "The Villa Deletion Has Failure";
                return RedirectToAction("Error", "Home");
            }

            if (!string.IsNullOrEmpty(obj.ImageUrl))
            {
                var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, obj.ImageUrl.TrimStart('\\'));
                if (System.IO.File.Exists(oldImagePath))
                {
                    System.IO.File.Delete(oldImagePath);
                }
            }

            _unitOfWork.Villa.Remove(obj);
            _unitOfWork.Save();
            TempData["success"] = "The Villa Has Deleted SuccessFully";
            return RedirectToAction("Index", "Villa");
        }
    }
}
