using System.Collections.Generic;
using System.Threading.Tasks;

namespace Sample.DataAccess
{
    public interface ITankReadingRepository
    {
        Task<long> InsertAsync(TankReadingRecord reading);

        Task<IReadOnlyList<TankReadingRecord>> ListByTankAsync(int tankId, int take);
    }
}
