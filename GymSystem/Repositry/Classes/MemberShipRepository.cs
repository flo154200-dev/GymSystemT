using System.Linq.Expressions;
using GymSystem.Contexts;
using GymSystem.Entities;
using GymSystem.Repositry.Interfacse;
using Microsoft.EntityFrameworkCore;

namespace GymSystem.Repositry.Classes
{
	public class MemberShipRepository : IMemberShipRepository
	{
		private GymDbContext _dbContext;
		public MemberShipRepository(GymDbContext dbContext)
		{
			_dbContext = dbContext;
		}
		public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> predicat, CancellationToken ct = default)
		{
			return await _dbContext.MemberShips.AnyAsync(predicat);
		}
	}
}
