using Microsoft.AspNetCore.Mvc;
using GymManagment.DAL.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using GymManagment.DAL.Repository.Class;
namespace GymManagment.DAL.Controllers
{
    public class PlansController : Controller
    {
        //private readonly GymDbContext dbContext = new GymDbContext();
        //public PlansController()
        //{
        //    dbContext = new GymDbContext();
        //}
        private readonly IPlanRepository planRepository;
        public PlansController(IPlanRepository repository)
        {
            planRepository = repository;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans =await planRepository.GetAllPlansAsync(ct: ct);
            return View(plans);
        }
        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            var plan = await planRepository.GetPlanByIdAsync(id , ct: ct);
            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }
    }
}
