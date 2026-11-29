using GymSystem.Entities;
using GymSystem.Repositry.Classes;

namespace GymSystem.Repositry.Interfacse
{
	public interface IPlanRepository
	{
		Task<IEnumerable<Plans>> GetAllAsynce(CancellationToken ct = default);
		Task<Plans?> GetPlansAsynce(int Id, CancellationToken ct = default);
		Task<int> UpdateAsynce(CancellationToken ct = default);
	}
}
