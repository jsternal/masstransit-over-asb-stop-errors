using System.Threading.Tasks;

namespace Sample.DataAccess
{
    public interface ITankRepository
    {
        Task<TankRecord> GetAsync(int tankId);
    }
}
