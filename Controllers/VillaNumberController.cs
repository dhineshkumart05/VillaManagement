using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VillaManagement.Application.Common.Interfaces;
using VillaManagement.Domain.Entities;
using VillaManagement.Infrastructure.Data;
using VillaManagement.ViewModels;

namespace VillaManagement.Controllers
{
    public class VillaNumberController : Controller
    {
        //private readonly ApplicationDbContext _db;

        //public VillaNumberController(ApplicationDbContext db)
        //{
        //    _db = db;
        //}
        //public IActionResult Index()
        //{
        //    var VillaNumber = _db.VillaNumbers.Include(i => i.Villa).ToList();
        //    return View(VillaNumber);
        //}

        //public IActionResult Create()
        //{

        //    VillaNumberVM villaNumberVM = new() 
        //    {

        //        VillaList = _db.Villas.ToList().Select(i => new SelectListItem
        //        {
        //            Text = i.Name,
        //            Value = i.Id.ToString()
        //        })
        //    };  

        //    //IEnumerable<SelectListItem> list = _db.Villas.Select(i => new SelectListItem
        //    //{
        //    //    Text = i.Name,
        //    //    Value = i.Id.ToString()
        //    //});

        //    //ViewBag.VillaList = list;
        //    //ViewData["VillaList"] = list;

        //    return View(villaNumberVM);
        //}

        //[HttpPost]
        //public IActionResult Create(VillaNumberVM obj)
        //{

        //    //ModelState.Remove("Villa");
        //    // It is used to remove the validation of the Villa property if you don't want to validate it.

        //    bool isVillaNumberExists = _db.VillaNumbers.Any(u => u.Villa_Number == obj.VillaNumber.Villa_Number);



        //    if (ModelState.IsValid && !isVillaNumberExists )
        //    {
        //        _db.VillaNumbers.Add(obj.VillaNumber);
        //        _db.SaveChanges();
        //        TempData["success"] = "The Villa Number Has Created SuccessFully";

        //        return RedirectToAction("Index", "VillaNumber");
        //        //return RedirectToAction(nameof(Index), "VillaNumber");
        //    }

        //    if (isVillaNumberExists)
        //    {
        //        TempData["error"] = "The Villa Number Has Already Exists";

        //    }

        //    obj.VillaList = _db.Villas.ToList().Select(i => new SelectListItem
        //    {
        //        Text = i.Name,
        //        Value = i.Id.ToString()
        //    });

        //    return View(obj);
        //}

        //public IActionResult Update(int VillaNumberId)
        //{
        //    VillaNumberVM villaNumberVM = new()
        //    {

        //        VillaList = _db.Villas.ToList().Select(i => new SelectListItem
        //        {
        //            Text = i.Name,
        //            Value = i.Id.ToString()
        //        }),
        //        VillaNumber = _db.VillaNumbers.FirstOrDefault(x => x.Villa_Number == VillaNumberId)
        //    };



        //    if (villaNumberVM.VillaList == null)
        //    {
        //        TempData["error"] = "The Villa Updation Has Failure";
        //        return RedirectToAction("Error", "Home");
        //    }

        //    return View(villaNumberVM);
        //}

        //[HttpPost]
        //public IActionResult Update(VillaNumberVM obj)
        //{


        //    if (ModelState.IsValid  )
        //    {
        //        _db.VillaNumbers.Update(obj.VillaNumber);
        //        _db.SaveChanges();
        //        TempData["success"] = "The Villa Number Has Updated SuccessFully";

        //        return RedirectToAction("Index", "VillaNumber");
        //    }

        //    obj.VillaList = _db.Villas.ToList().Select(i => new SelectListItem
        //    {
        //        Text = i.Name,
        //        Value = i.Id.ToString()
        //    });

        //    return View(obj);
        //}


        //public IActionResult Delete(int VillaNumberId)
        //{


        //    VillaNumber? obj = _db.VillaNumbers.FirstOrDefault(x => x.Villa_Number == VillaNumberId);

        //    if (obj == null)
        //    {
        //        TempData["error"] = "The Villa Number Deletion Has Failure";
        //        return RedirectToAction("Error", "Home");
        //    }
        //    _db.Remove(obj);
        //    _db.SaveChanges();
        //    TempData["success"] = "The Villa Number Has Deleted SuccessFully";
        //    return RedirectToAction("Index", "VillaNumber");
        //}


        private readonly IUnitOfWork _unitOfWork;
        public VillaNumberController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var VillaNumber = _unitOfWork.VillaNumber.GetAll(IncludeProject: "Villa"); //_db.VillaNumbers.Include(i => i.Villa).ToList();
            return View(VillaNumber);
        }

        public IActionResult Create()
        {

            VillaNumberVM villaNumberVM = new()
            {

                VillaList = _unitOfWork.Villa.GetAll().Select(i => new SelectListItem
                {
                    Text = i.Name,
                    Value = i.Id.ToString()
                })
            };

            //IEnumerable<SelectListItem> list = _db.Villas.Select(i => new SelectListItem
            //{
            //    Text = i.Name,
            //    Value = i.Id.ToString()
            //});

            //ViewBag.VillaList = list;
            //ViewData["VillaList"] = list;

            return View(villaNumberVM);
        }

        [HttpPost]
        public IActionResult Create(VillaNumberVM obj)
        {

            //ModelState.Remove("Villa");
            // It is used to remove the validation of the Villa property if you don't want to validate it.

            bool isVillaNumberExists = _unitOfWork.VillaNumber.Any(u => u.Villa_Number == obj.VillaNumber.Villa_Number);



            if (ModelState.IsValid && !isVillaNumberExists)
            {
                _unitOfWork.VillaNumber.Add(obj.VillaNumber);
                _unitOfWork.Save();
                TempData["success"] = "The Villa Number Has Created SuccessFully";

                return RedirectToAction("Index", "VillaNumber");
                //return RedirectToAction(nameof(Index), "VillaNumber");
            }

            if (isVillaNumberExists)
            {
                TempData["error"] = "The Villa Number Has Already Exists";

            }

            obj.VillaList = _unitOfWork.Villa.GetAll().Select(i => new SelectListItem
            {
                Text = i.Name,
                Value = i.Id.ToString()
            });

            return View(obj);
        }

        public IActionResult Update(int VillaNumberId)
        {
            VillaNumberVM villaNumberVM = new()
            {

                VillaList = _unitOfWork.Villa.GetAll().Select(i => new SelectListItem
                {
                    Text = i.Name,
                    Value = i.Id.ToString()
                }),
                VillaNumber = _unitOfWork.VillaNumber.Get(x => x.Villa_Number == VillaNumberId)
            };



            if (villaNumberVM.VillaList == null)
            {
                TempData["error"] = "The Villa Updation Has Failure";
                return RedirectToAction("Error", "Home");
            }

            return View(villaNumberVM);
        }

        [HttpPost]
        public IActionResult Update(VillaNumberVM obj)
        {


            if (ModelState.IsValid)
            {
                _unitOfWork.VillaNumber.Update(obj.VillaNumber);
                _unitOfWork.Save();
                TempData["success"] = "The Villa Number Has Updated SuccessFully";

                return RedirectToAction("Index", "VillaNumber");
            }

            obj.VillaList = _unitOfWork.Villa.GetAll().Select(i => new SelectListItem
            {
                Text = i.Name,
                Value = i.Id.ToString()
            });

            return View(obj);
        }


        public IActionResult Delete(int VillaNumberId)
        {


            VillaNumber? obj = _unitOfWork.VillaNumber.Get(x => x.Villa_Number == VillaNumberId);

            if (obj == null)
            {
                TempData["error"] = "The Villa Number Deletion Has Failure";
                return RedirectToAction("Error", "Home");
            }
            _unitOfWork.VillaNumber.Remove(obj);
            _unitOfWork.Save();
            TempData["success"] = "The Villa Number Has Deleted SuccessFully";
            return RedirectToAction("Index", "VillaNumber");
        }
    }
}
