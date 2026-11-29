using GymSystem.Contexts;
using GymSystem.Repositry.Classes;
using GymSystem.Repositry.Interfacse;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Controllers
{
	public class PlanController : Controller
	{
		private IPlanRepository _planRepository;
		private IMemberShipRepository _memberShipRepository;
		public PlanController(IPlanRepository planRepository,IMemberShipRepository memberShipRepository)
		{
			_planRepository = planRepository;
			_memberShipRepository = memberShipRepository;
		}
		public async  Task<IActionResult> Index()
		{
			var plans = await _planRepository.GetAllAsynce();
			return View(plans);
		}
		[HttpGet]
		public async Task<ActionResult> Edit(int Id ,CancellationToken ct )
		{
			var plan = await _planRepository.GetPlansAsynce(Id);
			if (plan is null || !plan.IsActive)
			{
				return NotFound();
			}
			var hasCurrentMemberShip = await _memberShipRepository.AnyAsync(x => x.PlaneId == Id&& x.EndDate > DateTime.Now,ct);
			if(hasCurrentMemberShip){
				return BadRequest();
			}
			return View(plan);
		}
	}
}
