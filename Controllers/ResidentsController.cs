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

        //view method//
        public async Task<IActionResult> Index()
        {
            var residents = await _residentsServices.GetAll();
            return View(residents);
        }

        public IActionResult Create()
        {
            return View();
        }


        //create method//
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

        //edit method//
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var residents = await _residentsServices.GetAll();
            var resident = residents.FirstOrDefault(r => r.Flat_Number == id);

            return View(resident);
        }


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

        //delete method//
        [HttpGet]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var residents = await _residentsServices.GetAll();
            var resident = residents.FirstOrDefault(r => r.Flat_Number == id);

            if (resident == null)
                return NotFound();

            return View(resident);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _residentsServices.Delete(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult GetChartData()
        {
            return Json(_residentsServices.GetChartData());
        }

    }
}