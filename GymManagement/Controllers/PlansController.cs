using GymManagement.DBContext;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagement.Controllers
{
    public class PlansController : Controller
    {
        public GymDBContext Context = new GymDBContext();

        public async Task<IActionResult> Index()
        {
            var plans = await Context.Plans.ToListAsync();

            return View(plans);
        }
        public async Task<IActionResult> Details(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }
            else
            {
                var plan = await Context.Plans.FirstOrDefaultAsync(x => x.Id == id);
                if (plan == null)
                {
                    return RedirectToAction(nameof(Index));
                }
                return View(plan);
            }
        }
    }
}
