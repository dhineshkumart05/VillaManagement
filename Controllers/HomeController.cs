using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VillaManagement.Application.Common.Interfaces;
using VillaManagement.Models;
using VillaManagement.ViewModels;

namespace VillaManagement.Controllers
{
    public class HomeController : Controller
    {

        private readonly IUnitOfWork _unitOfWork;

        public HomeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            HomeVM homeVM = new() { 
                Villas = _unitOfWork.Villa.GetAll(IncludeProject: "VillaAmenity"),
                Nights = 1,
                CheckInDate = DateOnly.FromDateTime(DateTime.Now),
            };

            return View(homeVM);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
