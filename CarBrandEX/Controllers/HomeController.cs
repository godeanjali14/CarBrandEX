using CarBrandEX.Database;
using CarBrandEX.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.Design;

namespace CarBrandEX.Controllers
{
    public class HomeController : Controller
    {
        Context ct;
        public HomeController(Context ct)
        {
            this.ct = ct;
        }

        public IActionResult Index()
        {
            ViewBag.CityID = new SelectList(this.ct.Cities.ToList(), "CityID", "CityName");
            var r = from t in this.ct.Brands
                    join t1 in this.ct.Cars
                    on t.BrandID equals t1.BrandID
                    group t1 by t.BrandName into g
                    select new CarBrandVM
                    {
                        CarBrandName = g.Key,
                        CountOfCars = g.Count(),
                    };
            return View(r.ToList());    
        }
        public IActionResult SearchBYCity(Int64 CityID=0)
        {
            ViewBag.CityID = new SelectList(this.ct.Cities.ToList(), "CityID", "CityName");
            if (CityID==0)
            {
                var v = from t in this.ct.Brands
                        join t1 in this.ct.Cars
                        on t.BrandID equals t1.BrandID
                        group t1 by t.BrandName into g
                        select new CarBrandVM
                        {
                            CarBrandName = g.Key,
                            CountOfCars = g.Count(),
                        };
                return View("Index",v.ToList());    
           }
            else
            {
                var v = from t in this.ct.Brands
                        join t1 in this.ct.Cars
                        on t.BrandID equals t1.BrandID
                        join t2 in this.ct.CarOwners
                        on t1.CarID equals t2.CarID
                        join t3 in this.ct.Cities
                        on t2.CityID equals t3.CityID
                        where t2.CityID == CityID
                        group t1 by t.BrandName into g
                        select new CarBrandVM
                        {
                            CarBrandName = g.Key,
                            CountOfCars = g.Count()
                        };

                return View("Index", v.ToList());
            }
        }
    }
}
