using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Assignment.Contexts;

namespace MVC_Assignment.Controllers
{
    public class PlansController : Controller
    {
        //public IActionResult Test()
        //{
        //    return View(); // Razor Page: Views/Plans/Test.cshtml
        //}

        public async Task<IActionResult> Index()
        {
            using GymDbContext context = new GymDbContext();

            var plans = await context.Plans.ToListAsync();

            return View(plans);
        }
    }
}
