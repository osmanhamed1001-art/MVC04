using GymManagementG04.Entitys;

namespace GymManagementG04.Repositorys.Interface
{
    public interface IplanRepository
    {
      Task < IEnumerable<Plan>> GetAllasnyc(CancellationToken ct=default);

      Task <Plan?> GetById(int id,CancellationToken ct=default);
      Task<int> upDateAsync(CancellationToken ct = default);
    }
}
