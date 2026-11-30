using GymManagementG04.DbContexts;
using GymManagementG04.Entitys;
using GymManagementG04.PlanViewModel;
using GymManagementG04.Repositorys.Classes;
using GymManagementG04.Repositorys.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementG04.Controllers
{
    public class PlanController : Controller
    {

        private readonly IplanRepository _planRepository;

        public IMemberShipRepository _memberShipRepository;


        public PlanController(IplanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {


            var plans = await _planRepository.GetAllasnyc(ct);

            var palnview = plans.Select(x => new Viewplan() 
            
            {
                Id=x.Id,
                Name = x.Name,
                DurationDays = x.DurationDays,
                Description = x.Description,
                Price = x.Price,
                IsActive = x.IsActive,

            });

            return View(palnview);


        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetById(id, ct);

            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return RedirectToAction(nameof(Index));
            }
            var PlanViewModel = new EditPlanVievmodel()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price

            };

            return View(PlanViewModel);
        }
         
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> EditAsync(int id,EditPlanVievmodel plan , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }
            var planfromdb = await _planRepository.GetById(id,ct);

            if (planfromdb is null || !planfromdb.IsActive)
            {
                return RedirectToAction(nameof(Index));
            }
            var flag = await _memberShipRepository.AnyAsync(M => M.Id == id && M.EndDate > DateTime.Now, ct);
            if (flag)
            {
                return RedirectToAction(nameof(Index));
            }
            planfromdb.Price = plan.Price;
            planfromdb.Description = plan.Description;
            planfromdb.DurationDays = plan.DurationDays;
            planfromdb.UpdateAt = DateTime.Now;

            
           var result= await _planRepository.upDateAsync(ct);
            if (result > 0)
            {
                return RedirectToAction(nameof(Index));
            }


            return View(plan);

            
        }

        


    }
}
