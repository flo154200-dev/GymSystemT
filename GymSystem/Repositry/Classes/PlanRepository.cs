using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositry.Interfacse;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repositry.Classes
{
	public class PlanRepository : IPlanRepository
	{
		private GymDbContext _dbContext;
		public PlanRepository(GymDbContext dbContext)
		{
			_dbContext = dbContext;
		}
		public async Task<IEnumerable<Plans>> GetAllAsynce(CancellationToken ct = default)
		{
			return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
		}

		public async Task<Plans?> GetPlansAsynce(int Id, CancellationToken ct = default)
		{
			return await _dbContext.Plans.FindAsync([Id], cancellationToken: ct);
		}

		public async Task<int> UpdateAsynce(CancellationToken ct = default)
		{
			try
			{
				return await _dbContext.SaveChangesAsync(ct);

			}
			catch (Exception ex)
			{

				Console.WriteLine(ex);
				return 0;
			}
		}
	}
}
