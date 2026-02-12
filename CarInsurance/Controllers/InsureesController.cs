using System;
using System.Linq;
using System.Web.Mvc;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class InsureesController : Controller
    {
        private InsuranceEntities db = new InsuranceEntities();

        public ActionResult Index()
        {
            return View(db.Insurees.ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Insuree insuree)
        {
            if (!ModelState.IsValid)
            {
                return View(insuree);
            }

            decimal quote = 50m;

            int age = DateTime.Now.Year - insuree.DateOfBirth.Year;
            if (DateTime.Now < insuree.DateOfBirth.AddYears(age)) age--;

            if (age <= 18) quote += 100m;
            else if (age <= 25) quote += 50m;
            else quote += 25m;

            if (insuree.CarYear < 2000 || insuree.CarYear > 2015)
                quote += 25m;

            string make = (insuree.CarMake ?? "").ToLower();
            string model = (insuree.CarModel ?? "").ToLower();

            if (make == "porsche")
            {
                quote += 25m;
                if (model == "911 carrera")
                    quote += 25m;
            }

            quote += insuree.SpeedingTickets * 10m;

            if (insuree.DUI)
                quote *= 1.25m;

            insuree.Quote = quote;

            db.Insurees.Add(insuree);
            db.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}



