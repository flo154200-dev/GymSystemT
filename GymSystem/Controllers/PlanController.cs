using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositry.Classes;
using GymSystem.Repositry.Interfacse;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace GymSystem.Controllers
{
	public class PlanController : Controller
	{
		private IPlanRepository _planRepository;
		private IMemberShipRepository _memberShipRepository;
		public PlanController(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
		{
			_planRepository = planRepository;
			_memberShipRepository = memberShipRepository;
		}
		public async Task<IActionResult> Index()
		{
			var plans = await _planRepository.GetAllAsynce();
			return View(plans);
		}
		[HttpGet]
		public async Task<IActionResult> Edit(int Id, CancellationToken ct)
		{
			var plan = await _planRepository.GetPlansAsynce(Id);
			if (plan is null || !plan.IsActive)
			{
				TempData["ErrorMessage"] = "This Plan Can`t Edit";
				return RedirectToAction(nameof(Index));
			}
			var hasCurrentMemberShip = await _memberShipRepository.AnyAsync(x => x.PlaneId == Id && x.EndDate > DateTime.Now, ct);
			if (hasCurrentMemberShip)
			{
				TempData["ErrorMessage"] = "This Plan Has MemberShip";
				return RedirectToAction(nameof(Index));
			}
			return View(plan);

		}
		public async Task<IActionResult> Edit([FromRoute] int id, Plans UpdatePlan, CancellationToken ct)
		{
			if (!ModelState.IsValid)  return View(UpdatePlan); 
			var plan = await _planRepository.GetPlansAsynce(id);
			if (plan is null || !plan.IsActive)
			{
				TempData["ErrorMessage"] = "This Plan Can`t Edit";
				return RedirectToAction(nameof(Index));
			}
			var hasCurrentMemberShip = await _memberShipRepository.AnyAsync(x => x.PlaneId == id && x.EndDate > DateTime.Now, ct);
			if (hasCurrentMemberShip)
			{
				TempData["ErrorMessage"] = "This Plan Has MemberShip";
				return RedirectToAction(nameof(Index));
			}
			plan.Price = UpdatePlan.Price;
			plan.Description = UpdatePlan.Description;
			plan.DurationDays = UpdatePlan.DurationDays;
			var result = await _planRepository.UpdateAsynce(ct);
			if(result ==0){

				TempData["ErrorMessage"] = "faild to update";
				return RedirectToAction(nameof(Index));
			}
			TempData["SucssesMessage"] = "Sucsses";
			return RedirectToAction(nameof(Index));

		}
	}
}
