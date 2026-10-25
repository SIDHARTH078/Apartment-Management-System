using Apartment_Management_System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Apartment_Management_System.Models;
using Apartment_Management_System.Data.Service;

namespace Apartment_Management_System.Controllers
{
    public class ResidentsController : Controller
    {
        private readonly IResidentsService _residentsServices;

        public ResidentsController(IResidentsService residentsServices)
        {
            _residentsServices = residentsServices;
        }

        public async Task<IActionResult> Index()
        {
            var residents = await _residentsServices.GetAll();
            return View(residents);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Resident resident)
        {
            if (ModelState.IsValid)
            {
                await _residentsServices.Add(resident);
                return RedirectToAction("Index");
            }

            return View(resident);
        }

        [HttpGet]
        [HttpPost]
        public async Task<IActionResult> Edit(Resident resident)
        {
            if (ModelState.IsValid)
            {
                await _residentsServices.Update(resident);
                return RedirectToAction("Index");
            }

            return View(resident);
        }
    }
}