using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VillaManagement.Application.Common.Interfaces;
using VillaManagement.Domain.Entities;
using VillaManagement.ViewModels;

namespace VillaManagement.Controllers
{
    public class AmenityController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        public AmenityController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public IActionResult Index()
        {
            var Amenity = _unitOfWork.Amenity.GetAll(IncludeProject: "Villa"); //_db.Amenitys.Include(i => i.Villa).ToList();
            return View(Amenity);
        }

        public IActionResult Create()
        {

            AmenityVM AmenityVM = new()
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

            return View(AmenityVM);
        }

        [HttpPost]
        public IActionResult Create(AmenityVM obj)
        {

            //ModelState.Remove("Villa");
            // It is used to remove the validation of the Villa property if you don't want to validate it.

      

            if (ModelState.IsValid )
            {
                _unitOfWork.Amenity.Add(obj.Amenity);
                _unitOfWork.Save();
                TempData["success"] = "The Amenity Has Created SuccessFully";

                return RedirectToAction("Index", "Amenity");
                //return RedirectToAction(nameof(Index), "Amenity");
            }


            obj.VillaList = _unitOfWork.Villa.GetAll().Select(i => new SelectListItem
            {
                Text = i.Name,
                Value = i.Id.ToString()
            });

            return View(obj);
        }

        public IActionResult Update(int AmenityId)
        {
            AmenityVM AmenityVM = new()
            {

                VillaList = _unitOfWork.Villa.GetAll().Select(i => new SelectListItem
                {
                    Text = i.Name,
                    Value = i.Id.ToString()
                }),
                Amenity = _unitOfWork.Amenity.Get(x => x.Id == AmenityId)
            };



            if (AmenityVM.VillaList == null)
            {
                TempData["error"] = "The Amenity Updation Has Failure";
                return RedirectToAction("Error", "Home");
            }

            return View(AmenityVM);
        }

        [HttpPost]
        public IActionResult Update(AmenityVM obj)
        {


            if (ModelState.IsValid)
            {
                _unitOfWork.Amenity.Update(obj.Amenity);
                _unitOfWork.Save();
                TempData["success"] = "The Amenity Has Updated SuccessFully";

                return RedirectToAction("Index", "Amenity");
            }

            obj.VillaList = _unitOfWork.Villa.GetAll().Select(i => new SelectListItem
            {
                Text = i.Name,
                Value = i.Id.ToString()
            });

            return View(obj);
        }


        public IActionResult Delete(int AmenityId)
        {


            Amenity? obj = _unitOfWork.Amenity.Get(x => x.Id == AmenityId);

            if (obj == null)
            {
                TempData["error"] = "The Amenity Deletion Has Failure";
                return RedirectToAction("Error", "Home");
            }
            _unitOfWork.Amenity.Remove(obj);
            _unitOfWork.Save();
            TempData["success"] = "The Amenity Has Deleted SuccessFully";
            return RedirectToAction("Index", "Amenity");
        }
    }
}
