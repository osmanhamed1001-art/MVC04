using GymManagementG04.Entitys;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Interface
{
    public interface IMemberShipRepository
    {
        Task<bool> AnyAsync( Expression <Func<MemberShip,bool>> predicata, CancellationToken ct);
    }
}
