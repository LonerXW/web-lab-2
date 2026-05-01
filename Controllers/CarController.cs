using CarParkWebApp.Models;
using CarParkWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace CarParkWebApp.Controllers
{
    public class CarController : Controller
    {
        private readonly ICarService _carService;
        private readonly IManufacturerService _manufacturerService;

        public CarController(ICarService carService, IManufacturerService manufacturerService)
        {
            _carService = carService;
            _manufacturerService = manufacturerService;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _carService.GetAllCarsAsync();
            return View(cars);
        }

        public async Task<IActionResult> Details(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null)
            {
                return NotFound();
            }
            return View(car);
        }

        public async Task<IActionResult> Create()
        {
            var manufacturers = await _manufacturerService.GetAllManufacturersAsync();
            ViewBag.ManufacturerId = new SelectList(manufacturers, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Model,Year,Price,ManufacturerId")] Car car)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _carService.CreateCarAsync(car);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Не вдалося зберегти зміни. Спробуйте ще раз.");
                }
            }
            var manufacturers = await _manufacturerService.GetAllManufacturersAsync();
            ViewBag.ManufacturerId = new SelectList(manufacturers, "Id", "Name", car.ManufacturerId);
            return View(car);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null)
            {
                return NotFound();
            }
            var manufacturers = await _manufacturerService.GetAllManufacturersAsync();
            ViewBag.ManufacturerId = new SelectList(manufacturers, "Id", "Name", car.ManufacturerId);
            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Model,Year,Price,ManufacturerId")] Car car)
        {
            if (id != car.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _carService.UpdateCarAsync(car);
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    var existingCar = await _carService.GetCarByIdAsync(car.Id);
                    if (existingCar == null)
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                catch (Exception)
                {
                    ModelState.AddModelError("", "Не вдалося зберегти зміни. Спробуйте ще раз.");
                }
            }
            var manufacturers = await _manufacturerService.GetAllManufacturersAsync();
            ViewBag.ManufacturerId = new SelectList(manufacturers, "Id", "Name", car.ManufacturerId);
            return View(car);
        }

        public async Task<IActionResult> Delete(int id, bool? saveChangesError = false)
        {
            var car = await _carService.GetCarByIdAsync(id);
            if (car == null)
            {
                return NotFound();
            }

            if (saveChangesError.GetValueOrDefault())
            {
                ViewData["ErrorMessage"] = "Не вдалося видалити запис. Можливо, він використовується іншими даними.";
            }

            return View(car);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _carService.DeleteCarAsync(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                return RedirectToAction(nameof(Delete), new { id = id, saveChangesError = true });
            }
        }
    }
}
