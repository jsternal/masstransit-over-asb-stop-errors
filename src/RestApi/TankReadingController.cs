using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Sample.RestApi.Interface;
using Sample.Services;

namespace Sample.RestApi
{
    public class TankReadingController
    {
        private readonly TankReadingService _service;

        public TankReadingController(TankReadingService service)
        {
            _service = service;
        }

        public async Task<IReadOnlyList<TankReadingDto>> List(int tankId)
        {
            var readings = await _service.RecentAsync(tankId);
            return readings.Select(r => new TankReadingDto
            {
                TankReadingId = r.TankReadingId,
                LevelLitres = r.LevelLitres,
                TakenUtc = r.TakenUtc,
                TakenBy = r.TakenBy,
            }).ToList();
        }

        public Task<long> Post(int tankId, TankReadingDto reading)
        {
            return _service.RecordAsync(tankId, reading.LevelLitres, reading.TakenUtc, reading.TakenBy);
        }
    }
}
