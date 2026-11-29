using System.Linq.Expressions;
using GymSystem.Entities;

namespace GymSystem.Repositry.Interfacse
{
	public interface IMemberShipRepository
	{
		Task<bool> AnyAsync(Expression <Func<MemberShip, bool>> predicat, CancellationToken ct = default);
	}
}
